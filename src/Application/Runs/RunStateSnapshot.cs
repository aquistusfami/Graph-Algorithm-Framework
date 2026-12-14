using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Application.Runs;

public sealed class RunStateSnapshot
{
    public int Position { get; }
    public int TotalSteps { get; }
    public RunSessionStatus Status { get; }
    public IReadOnlyDictionary<string, VertexStatus> VertexStatuses { get; }
    public IReadOnlyDictionary<string, string> VertexNotes { get; }
    public IReadOnlyDictionary<(string From, string To), string> EdgeNotes { get; }
    public (string From, string To)? HighlightedEdge { get; }
    public string StructureName { get; }
    public IReadOnlyList<string> StructureContents { get; }
    public IReadOnlyList<string> PseudocodeLines { get; }
    public int? HighlightedLine { get; }
    public string Explanation { get; }
    public string? ResultSummary { get; }

    public RunStateSnapshot(
        int position,
        int totalSteps,
        RunSessionStatus status,
        IReadOnlyDictionary<string, VertexStatus> vertexStatuses,
        IReadOnlyDictionary<string, string> vertexNotes,
        IReadOnlyDictionary<(string From, string To), string> edgeNotes,
        (string From, string To)? highlightedEdge,
        string structureName,
        IReadOnlyList<string> structureContents,
        IReadOnlyList<string> pseudocodeLines,
        int? highlightedLine,
        string explanation,
        string? resultSummary
    )
    {
        ArgumentNullException.ThrowIfNull(vertexStatuses);
        ArgumentNullException.ThrowIfNull(vertexNotes);
        ArgumentNullException.ThrowIfNull(edgeNotes);
        ArgumentNullException.ThrowIfNull(structureName);
        ArgumentNullException.ThrowIfNull(structureContents);
        ArgumentNullException.ThrowIfNull(pseudocodeLines);
        ArgumentNullException.ThrowIfNull(explanation);

        Position = position;
        TotalSteps = totalSteps;
        Status = status;
        VertexStatuses = new Dictionary<string, VertexStatus>(vertexStatuses).AsReadOnly();
        VertexNotes = new Dictionary<string, string>(vertexNotes).AsReadOnly();
        EdgeNotes = new Dictionary<(string From, string To), string>(edgeNotes).AsReadOnly();
        HighlightedEdge = highlightedEdge;
        StructureName = structureName;
        StructureContents = new List<string>(structureContents).AsReadOnly();
        PseudocodeLines = new List<string>(pseudocodeLines).AsReadOnly();
        HighlightedLine = highlightedLine;
        Explanation = explanation;
        ResultSummary = resultSummary;
    }
}
