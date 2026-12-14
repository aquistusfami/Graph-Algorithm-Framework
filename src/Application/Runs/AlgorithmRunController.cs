using GraphAlgorithmFramework.Core.Graphs;
using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Application.Runs;

public sealed class AlgorithmRunController
{
    private RunSession? currentSession;
    private readonly double defaultRunSpeed;
    private readonly object syncRoot = new();

    public AlgorithmRunController(double defaultRunSpeed)
    {
        if (!double.IsFinite(defaultRunSpeed) || defaultRunSpeed <= 0)
        {
            throw new RunRuleException("Tốc độ chạy mặc định phải là số hữu hạn lớn hơn 0.");
        }
        this.defaultRunSpeed = defaultRunSpeed;
    }

    public bool HasSession
    {
        get
        {
            lock (syncRoot)
            {
                return currentSession is not null;
            }
        }
    }

    public void CreateSession(IReadOnlyGraph graph, IGraphAlgorithm algorithm, RunParameters parameters)
    {
        lock (syncRoot)
        {
            if (currentSession is not null)
            {
                throw new RunRuleException("Đang có phiên chạy, hãy dừng phiên hiện tại trước.");
            }
            currentSession = new RunSession(graph, algorithm, parameters, defaultRunSpeed);
        }
    }

    public RunStateSnapshot? GetRunState()
    {
        lock (syncRoot)
        {
            if (currentSession is null)
            {
                return null;
            }

            var state = currentSession.RunState;
            var step = currentSession.GetCurrentStep();
            var resultSummary = currentSession.Position == currentSession.TotalSteps
                ? currentSession.Result.GetSummary()
                : null;

            return new RunStateSnapshot(
                position: currentSession.Position,
                totalSteps: currentSession.TotalSteps,
                status: currentSession.Status,
                vertexStatuses: state.VertexStatuses,
                vertexNotes: state.VertexNotes,
                edgeNotes: state.EdgeNotes,
                highlightedEdge: state.HighlightedEdge,
                structureName: state.StructureName,
                structureContents: state.StructureContents,
                pseudocodeLines: currentSession.Pseudocode.Lines,
                highlightedLine: step?.PseudocodeLineIndex,
                explanation: step?.Explanation ?? "Chưa bắt đầu",
                resultSummary: resultSummary
            );
        }
    }

    public void EndSession()
    {
        lock (syncRoot)
        {
            var session = GetRequiredSession();
            session.Stop();
            currentSession = null;
        }
    }

    public void Next()
    {
        lock (syncRoot)
        {
            GetRequiredSession().Next();
        }
    }

    public void Previous()
    {
        lock (syncRoot)
        {
            GetRequiredSession().Previous();
        }
    }

    public double Start()
    {
        lock (syncRoot)
        {
            var session = GetRequiredSession();
            session.Start();
            return session.Speed;
        }
    }

    public void Pause()
    {
        lock (syncRoot)
        {
            GetRequiredSession().Pause();
        }
    }

    public bool SetSpeed(double speed)
    {
        lock (syncRoot)
        {
            var session = GetRequiredSession();
            session.SetSpeed(speed);
            return session.Status == RunSessionStatus.Running;
        }
    }

    internal (bool advanced, bool shouldStopTimer) AdvanceAutomatically()
    {
        lock (syncRoot)
        {
            if (currentSession is null)
            {
                return (false, true);
            }

            var advanced = currentSession.AdvanceAutomatically();
            var shouldStopTimer = currentSession.Status != RunSessionStatus.Running;
            return (advanced, shouldStopTimer);
        }
    }
    private RunSession GetRequiredSession() => currentSession ?? throw new RunRuleException("Chưa có phiên chạy nào.");
}

