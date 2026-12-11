namespace GraphAlgorithmFramework.Core.Runs;

public sealed class Step : IStepCommand
{
    private readonly List<StepChange> changes;
    public int Number { get; }
    public int PseudocodeLineIndex { get; }
    public string Explanation { get; }

    public Step(int number, int pseudocodeLineIndex, string explanation, IReadOnlyList<StepChange> changes)
    {
        if (number <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(number));
        }
        if (pseudocodeLineIndex < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pseudocodeLineIndex));
        }
        ArgumentNullException.ThrowIfNull(explanation);
        if (string.IsNullOrWhiteSpace(explanation))
        {
            throw new ArgumentException("Đoạn giải thích không được để trống", nameof(explanation));
        }
        ArgumentNullException.ThrowIfNull(changes);
        var copy = new List<StepChange>(changes.Count);
        foreach (var change in changes)
        {
            if (change is null)
            {
                throw new ArgumentException("Danh sách thay đổi không được chứa phần tử null", nameof(changes));
            }
            copy.Add(change);
        }

        Number = number;
        PseudocodeLineIndex = pseudocodeLineIndex;
        Explanation = explanation;
        this.changes = copy;
    }

    public void Execute(RunState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        foreach (var change in changes)
        {
            change.Apply(state);
        }
    }

    public void Undo(RunState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        for (var i = changes.Count - 1; i >= 0; i--)
        {
            changes[i].Undo(state);
        }
    }
}
