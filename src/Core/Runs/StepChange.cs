namespace GraphAlgorithmFramework.Core.Runs;

public abstract class StepChange
{
    internal abstract void Apply(RunState state);
    internal abstract void Undo(RunState state);
}
