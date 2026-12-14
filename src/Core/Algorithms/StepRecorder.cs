using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Core.Algorithms;

internal sealed class StepRecorder
{
    private readonly RunState shadow;
    private readonly List<StepChange> pending = new();
    private readonly List<IStepCommand> steps = new();

    public int StructureCount => shadow.StructureContents.Count;
    public IReadOnlyList<IStepCommand> Steps => steps.AsReadOnly();

    public StepRecorder(IEnumerable<string> vertexLabels)
    {
        shadow = new RunState(vertexLabels);
    }

    public VertexStatus GetStatus(string label)
    {
        ArgumentNullException.ThrowIfNull(label);
        if (!shadow.VertexStatuses.TryGetValue(label, out var status))
        {
            throw new ArgumentException($"Không tìm thấy nhãn '{label}'.", nameof(label));
        }

        return status;
    }

    public void SetStructureName(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        var before = shadow.StructureName;
        if (before == name)
        {
            return;
        }

        Record(new StructureNameChange(before, name));
    }

    public void SetStatus(string label, VertexStatus status)
    {
        ArgumentNullException.ThrowIfNull(label);
        if (!shadow.VertexStatuses.TryGetValue(label, out var before))
        {
            throw new ArgumentException($"Không tìm thấy nhãn '{label}'.", nameof(label));
        }
        if (before == status)
        {
            return;
        }

        Record(new VertexStatusChange(label, before, status));
    }

    public void SetNote(string label, string? note)
    {
        ArgumentNullException.ThrowIfNull(label);
        if (!shadow.VertexStatuses.ContainsKey(label))
        {
            throw new ArgumentException($"Không tìm thấy nhãn '{label}'.", nameof(label));
        }
        var before = shadow.VertexNotes.GetValueOrDefault(label);
        if (before == note)
        {
            return;
        }

        Record(new VertexNoteChange(label, before, note));
    }

    public void SetEdgeNote((string From, string To) edge, string? note)
    {
        ArgumentNullException.ThrowIfNull(edge.From);
        ArgumentNullException.ThrowIfNull(edge.To);
        if (!shadow.VertexStatuses.ContainsKey(edge.From) || !shadow.VertexStatuses.ContainsKey(edge.To))
        {
            throw new ArgumentException($"Không tìm thấy nhãn '{edge.From}' hoặc '{edge.To}'.", nameof(edge));
        }
        var before = shadow.EdgeNotes.GetValueOrDefault(edge);
        if (before == note)
        {
            return;
        }

        Record(new EdgeNoteChange(edge, before, note));
    }

    public void SetHighlightedEdge((string From, string To)? edge)
    {
        var before = shadow.HighlightedEdge;
        if (before == edge)
        {
            return;
        }

        Record(new HighlightedEdgeChange(before, edge));
    }

    public void InsertAt(int index, string item)
    {
        Record(new StructureItemChange(StructureOperation.Insert, index, item));
    }

    public void Enqueue(string item)
    {
        InsertAt(shadow.StructureContents.Count, item);
    }

    public void RemoveAt(int index)
    {
        if (index < 0 || index >= shadow.StructureContents.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        var item = shadow.StructureContents[index];
        Record(new StructureItemChange(StructureOperation.Remove, index, item));
    }

    public void CommitStep(int pseudocodeLineIndex, string explanation)
    {
        steps.Add(new Step(steps.Count + 1, pseudocodeLineIndex, explanation, pending));
        pending.Clear();
    }
    private void Record(StepChange change)
    {
        change.Apply(shadow);
        pending.Add(change);
    }
}
