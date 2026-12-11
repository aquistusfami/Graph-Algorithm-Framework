namespace GraphAlgorithmFramework.Core.Runs;

public sealed class StructureNameChange : StepChange
{
    private readonly string before;
    private readonly string after;

    public StructureNameChange(string before, string after)
    {
        ArgumentNullException.ThrowIfNull(before);
        ArgumentNullException.ThrowIfNull(after);
        this.before = before;
        this.after = after;
    }

    internal override void Apply(RunState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        state.SetStructureName(after);
    }

    internal override void Undo(RunState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        state.SetStructureName(before);
    }
}
