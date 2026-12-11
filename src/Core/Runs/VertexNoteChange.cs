namespace GraphAlgorithmFramework.Core.Runs;

public sealed class VertexNoteChange : StepChange
{
    private readonly string label;
    private readonly string? before;
    private readonly string? after;

    public VertexNoteChange(string label, string? before, string? after)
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
        state.SetVertexNote(label, after);
    }

    internal override void Undo(RunState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        state.SetVertexNote(label, before);
    }
}
