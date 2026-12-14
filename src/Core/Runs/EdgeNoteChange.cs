namespace GraphAlgorithmFramework.Core.Runs;

public sealed class EdgeNoteChange : StepChange
{
    private readonly (string From, string To) edge;
    private readonly string? before;
    private readonly string? after;

    public EdgeNoteChange((string From, string To) edge, string? before, string? after)
    {
        ArgumentNullException.ThrowIfNull(edge.From);
        ArgumentNullException.ThrowIfNull(edge.To);

        if (string.IsNullOrWhiteSpace(edge.From))
        {
            throw new ArgumentException("Nhãn đỉnh đầu của cạnh không được để trống", nameof(edge));
        }
        if (string.IsNullOrWhiteSpace(edge.To))
        {
            throw new ArgumentException("Nhãn đỉnh cuối của cạnh không được để trống", nameof(edge));
        }

        this.edge = edge;
        this.before = before;
        this.after = after;
    }

    internal override void Apply(RunState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        state.SetEdgeNote(edge, after);
    }

    internal override void Undo(RunState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        state.SetEdgeNote(edge, before);
    }
}
