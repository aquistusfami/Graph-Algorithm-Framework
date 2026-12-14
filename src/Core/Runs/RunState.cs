namespace GraphAlgorithmFramework.Core.Runs;

public sealed class RunState
{
    private readonly Dictionary<string, VertexStatus> vertexStatuses = new();
    private readonly Dictionary<string, string> vertexNotes = new();
    private readonly Dictionary<(string From, string To), string> edgeNotes = new();
    private (string From, string To)? highlightedEdge;
    private string structureName = string.Empty;
    private readonly List<string> structureContents = new();

    public IReadOnlyDictionary<string, VertexStatus> VertexStatuses { get; }
    public IReadOnlyDictionary<string, string> VertexNotes { get; }
    public IReadOnlyDictionary<(string From, string To), string> EdgeNotes { get; }
    public (string From, string To)? HighlightedEdge => highlightedEdge;
    public string StructureName => structureName;
    public IReadOnlyList<string> StructureContents { get; }

    internal RunState(IEnumerable<string> vertexLabels)
    {
        ArgumentNullException.ThrowIfNull(vertexLabels);

        foreach (var label in vertexLabels)
        {
            if (string.IsNullOrWhiteSpace(label))
            {
                throw new ArgumentException("Nhãn không được để trống.", nameof(vertexLabels));
            }
            if (!vertexStatuses.TryAdd(label, VertexStatus.Unvisited))
            {
                throw new ArgumentException($"Nhãn '{label}' bị trùng.", nameof(vertexLabels));
            }
        }

        VertexStatuses = vertexStatuses.AsReadOnly();
        VertexNotes = vertexNotes.AsReadOnly();
        EdgeNotes = edgeNotes.AsReadOnly();
        StructureContents = structureContents.AsReadOnly();
    }

    internal void SetStructureName(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        structureName = name;
    }

    internal void SetVertexStatus(string label, VertexStatus status)
    {
        EnsureVertexExists(label, nameof(label));
        vertexStatuses[label] = status;
    }

    internal void SetVertexNote(string label, string? note)
    {
        EnsureVertexExists(label, nameof(label));
        if (note is null)
        {
            vertexNotes.Remove(label);
        }
        else
        {
            vertexNotes[label] = note;
        }
    }

    internal void SetEdgeNote((string From, string To) edge, string? note)
    {
        EnsureVertexExists(edge.From, nameof(edge));
        EnsureVertexExists(edge.To, nameof(edge));

        if (note is null)
        {
            edgeNotes.Remove(edge);
        }
        else
        {
            edgeNotes[edge] = note;
        }
    }
    internal void SetHighlightedEdge((string From, string To)? edge)
    {
        if (edge is { } value)
        {
            EnsureVertexExists(value.From, nameof(edge));
            EnsureVertexExists(value.To, nameof(edge));
        }

        highlightedEdge = edge;
    }

    internal void InsertItem(int index, string item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (index < 0 || index > structureContents.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        structureContents.Insert(index, item);
    }

    internal void RemoveItemAt(int index)
    {
        if (index < 0 || index >= structureContents.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        structureContents.RemoveAt(index);
    }

    private void EnsureVertexExists(string label, string paramName)
    {
        ArgumentNullException.ThrowIfNull(label, paramName);
        if (!vertexStatuses.ContainsKey(label))
        {
            throw new ArgumentException($"Không tìm thấy đỉnh '{label}'.", paramName);
        }
    }
}
