namespace GraphAlgorithmFramework.Core.Runs;

public sealed class HighlightedEdgeChange : StepChange
{
    private readonly (string From, string To)? before;
    private readonly (string From, string To)? after;

    public HighlightedEdgeChange((string From, string To)? before, (string From, string To)? after)
    {
        this.before = before;
        this.after = after;
    }

    internal override void Apply(RunState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        state.SetHighlightedEdge(after);
    }

    internal override void Undo(RunState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        state.SetHighlightedEdge(before);
    }
}
