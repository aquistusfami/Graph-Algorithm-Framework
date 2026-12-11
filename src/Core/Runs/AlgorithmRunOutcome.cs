namespace GraphAlgorithmFramework.Core.Runs;

public sealed class AlgorithmRunOutcome
{
    public IReadOnlyList<IStepCommand> Steps { get; }
    public RunResult Result { get; }

    public AlgorithmRunOutcome(IReadOnlyList<IStepCommand> steps, RunResult result)
    {
        ArgumentNullException.ThrowIfNull(steps);
        ArgumentNullException.ThrowIfNull(result);

        var copy = new List<IStepCommand>(steps.Count);
        foreach (var step in steps)
        {
            if (step is null)
            {
                throw new ArgumentException("Danh sách bước không được chứa null", nameof(steps));
            }
            copy.Add(step);
        }

        Steps = copy.AsReadOnly();
        Result = result;
    }
}
