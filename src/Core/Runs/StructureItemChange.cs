namespace GraphAlgorithmFramework.Core.Runs;

public sealed class StructureItemChange : StepChange
{
    private readonly StructureOperation operation;
    private readonly int index;
    private readonly string item;

    public StructureItemChange(StructureOperation operation, int index, string item)
    {
        if (!Enum.IsDefined(operation))
        {
            throw new ArgumentOutOfRangeException(nameof(operation));
        }
        if (index < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
        ArgumentNullException.ThrowIfNull(item);

        this.operation = operation;
        this.index = index;
        this.item = item;
    }

    internal override void Apply(RunState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (operation == StructureOperation.Insert)
        {
            state.InsertItem(index, item);
        }
        else
        {
            RemoveExpectedItem(state);
        }
    }

    internal override void Undo(RunState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (operation == StructureOperation.Insert)
        {
            RemoveExpectedItem(state);
        }
        else
        {
            state.InsertItem(index, item);
        }
    }

    private void RemoveExpectedItem(RunState state)
    {
        if (index < 0 || index >= state.StructureContents.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
        if (state.StructureContents[index] != item)
        {
            throw new ArgumentException($"Phần tử tại vị trí {index} là '{state.StructureContents[index]}' không phải '{item}'.");
        }

        state.RemoveItemAt(index);
    }
}
