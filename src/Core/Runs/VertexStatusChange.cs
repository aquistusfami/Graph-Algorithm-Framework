namespace GraphAlgorithmFramework.Core.Runs;

public sealed class VertexStatusChange : StepChange
{
    private readonly string label;
    private readonly VertexStatus before;
    private readonly VertexStatus after;

    public VertexStatusChange(string label, VertexStatus before, VertexStatus after)
    {
        ArgumentNullException.ThrowIfNull(label);
        if (string.IsNullOrWhiteSpace(label))
        {
            throw new ArgumentException("Nhãn không được để trống", nameof(label));
        }

        this.label = label;
        this.before = before;
        this.after = after;
    }

    internal override void Apply(RunState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        state.SetVertexStatus(label, after);
    }

    internal override void Undo(RunState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        state.SetVertexStatus(label, before);
    }
}
