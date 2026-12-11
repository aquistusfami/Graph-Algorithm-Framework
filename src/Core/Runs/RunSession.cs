using GraphAlgorithmFramework.Core.Graphs;

namespace GraphAlgorithmFramework.Core.Runs;

public sealed class RunSession
{
    private readonly Pseudocode pseudocode;
    private readonly IReadOnlyList<IStepCommand> steps;
    private readonly RunState runState;
    private int position;
    private RunSessionStatus status;
    private double speed;
    private readonly RunResult result;

    public RunState RunState => runState;
    public RunSessionStatus Status => status;
    public RunResult Result => result;
    public int Position => position;
    public int TotalSteps => steps.Count;
    public double Speed => speed;
    public Pseudocode Pseudocode => pseudocode;

    public RunSession(
        IReadOnlyGraph graph,
        IGraphAlgorithm algorithm,
        RunParameters parameters,
        double speed
    )
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(algorithm);
        ArgumentNullException.ThrowIfNull(parameters);
        ValidateSpeed(speed);

        algorithm.ValidateInput(graph, parameters);
        var outcome = algorithm.Run(graph, parameters);
        var algorithmPseudocode = algorithm.Pseudocode;
        if (outcome is null)
        {
            throw new RunRuleException("Thuật toán không trả về kết quả chạy.");
        }
        if (algorithmPseudocode is null)
        {
            throw new RunRuleException("Thuật toán không có mã giả.");
        }

        for (var i = 0; i < outcome.Steps.Count; i++)
        {
            var step = outcome.Steps[i];
            if (step.Number != i + 1)
            {
                throw new RunRuleException($"Số thứ tự bước không liên tiếp tại vị trí {i + 1}.");
            }
            if (!algorithmPseudocode.IsValidLine(step.PseudocodeLineIndex))
            {
                throw new RunRuleException($"Bước {step.Number} trỏ tới chỉ số dòng không hợp lệ ({step.PseudocodeLineIndex})");
            }
        }

        pseudocode = algorithmPseudocode;
        steps = outcome.Steps;
        result = outcome.Result;
        runState = new RunState(graph.Vertices.Select(v => v.Label));
        position = 0;
        status = RunSessionStatus.Ready;
        this.speed = speed;
    }

    public bool CanNext() => position < steps.Count;
    public bool CanPrevious() => position > 0;
    public IStepCommand? GetCurrentStep() => position == 0 ? null : steps[position - 1];

    public void Next()
    {
        EnsureNotStopped();
        if (status == RunSessionStatus.Running)
        {
            throw new RunRuleException("Không thể tiến bước thủ công khi phiên đang tự chạy.");
        }

        if (!CanNext())
        {
            throw new RunRuleException("Đã ở bước cuối cùng.");
        }

        steps[position].Execute(runState);
        position++;
    }

    public void Previous()
    {
        EnsureNotStopped();
        if (status == RunSessionStatus.Running)
        {
            throw new RunRuleException("Không thể lùi bước thủ công khi phiên đang tự chạy.");
        }

        if (!CanPrevious())
        {
            throw new RunRuleException("Đang ở mốc ban đầu, không thể lùi.");
        }
        steps[position - 1].Undo(runState);
        position--;
    }

    public bool AdvanceAutomatically()
    {
        if (status != RunSessionStatus.Running)
        {
            return false;
        }

        if (!CanNext())
        {
            status = RunSessionStatus.Paused;
            return false;
        }

        steps[position].Execute(runState);
        position++;

        if (!CanNext())
        {
            status = RunSessionStatus.Paused;
        }
        return true;
    }

    public void Start()
    {
        EnsureNotStopped();
        if (status == RunSessionStatus.Running)
        {
            return;
        }
        if (!CanNext())
        {
            throw new RunRuleException("Phiên chạy đã ở bước cuối, không thể tự chạy.");
        }

        status = RunSessionStatus.Running;
    }

    public void Pause()
    {
        EnsureNotStopped();
        if (status == RunSessionStatus.Running)
        {
            status = RunSessionStatus.Paused;
        }
    }

    public void Stop()
    {
        status = RunSessionStatus.Stopped;
    }

    public void SetSpeed(double newSpeed)
    {
        EnsureNotStopped();
        ValidateSpeed(newSpeed);
        speed = newSpeed;
    }

    private void EnsureNotStopped()
    {
        if (status == RunSessionStatus.Stopped)
        {
            throw new RunRuleException("Phiên chạy đã kết thúc.");
        }
    }

    private static void ValidateSpeed(double speed)
    {
        if (!double.IsFinite(speed) || speed <= 0)
        {
            throw new RunRuleException("Tốc độ chạy phải là số hữu hạn lớn hơn 0");
        }
    }
}
