namespace GraphAlgorithmFramework.Application.Runs;

public sealed class RunSessionController
{
    private readonly AlgorithmRunController runController;
    private readonly object timerLock = new();
    private System.Threading.Timer? timer;
    private long timerGeneration;

    public event EventHandler? StateChanged;

    public RunSessionController(AlgorithmRunController runController)
    {
        ArgumentNullException.ThrowIfNull(runController);
        this.runController = runController;
    }

    public void Next()
    {
        runController.Next();
        RaiseStateChanged();
    }

    public void Previous()
    {
        runController.Previous();
        RaiseStateChanged();
    }

    public void Play()
    {
        var speed = runController.Start();
        StartOrRestartTimer(speed);
        RaiseStateChanged();
    }
    public void Pause()
    {
        runController.Pause();
        StopTimer();
        RaiseStateChanged();
    }

    public void Stop()
    {
        runController.EndSession();
        StopTimer();
        RaiseStateChanged();
    }

    public void SetSpeed(double speed)
    {
        var isRunning = runController.SetSpeed(speed);
        if (isRunning)
        {
            StartOrRestartTimer(speed);
        }
        RaiseStateChanged();
    }

    private void AdvanceAutomatically(long generation)
    {
        lock (timerLock)
        {
            if (generation != timerGeneration)
            {
                return;
            }
        }

        try
        {
            var (advanced, shouldStopTimer) = runController.AdvanceAutomatically();

            if (shouldStopTimer)
            {
                lock (timerLock)
                {
                    if (generation == timerGeneration)
                    {
                        StopTimerLocked();
                    }
                }
            }

            if (advanced)
            {
                RaiseStateChanged();
            }
        }
        catch (Exception ex)
        {
            // Callback chạy trên luồng ThreadPool; bắt lỗi tại đây để không làm sập tiến trình.
            System.Diagnostics.Debug.WriteLine(ex);
            lock (timerLock)
            {
                if (generation == timerGeneration)
                {
                    StopTimerLocked();
                }
            }

            try
            {
                runController.Pause();
            }
            catch
            {
                // Phiên có thể đã bị Stop() xóa giữa chừng.
            }

            try
            {
                RaiseStateChanged();
            }
            catch
            {
                // Tránh vòng lỗi thứ hai từ handler UI làm sập luồng nền.
            }
        }
    }

    private void StartOrRestartTimer(double speed)
    {
        var periodMs = (int)Math.Clamp(Math.Round(1000.0 / speed), 1.0, int.MaxValue);
        lock (timerLock)
        {
            timerGeneration++;
            var generation = timerGeneration;
            timer?.Dispose();
            timer = new Timer(_ => AdvanceAutomatically(generation), null, periodMs, periodMs);
        }
    }

    private void StopTimer()
    {
        lock (timerLock)
        {
            StopTimerLocked();
        }
    }

    private void StopTimerLocked()
    {
        timerGeneration++;
        timer?.Dispose();
        timer = null;
    }

    private void RaiseStateChanged() => StateChanged?.Invoke(this, EventArgs.Empty);
}
