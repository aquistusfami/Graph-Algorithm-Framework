using System.Globalization;
using GraphAlgorithmFramework.Core.Graphs;

namespace GraphAlgorithmFramework.Core.Runs;

public sealed class FlowResult : RunResult
{
    private readonly double maxFlow;
    private readonly List<string> sourceSide;
    private readonly List<(string From, string To, double Capacity)> cutEdges;

    public double MaxFlow => maxFlow;
    public IReadOnlyList<string> SourceSide { get; }
    public IReadOnlyList<(string From, string To, double Capacity)> CutEdges { get; }

    public FlowResult(double maxFlow, IEnumerable<string> sourceSide, IEnumerable<(string From, string To, double Capacity)> cutEdges)
    {
        if (!double.IsFinite(maxFlow) || maxFlow < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxFlow));
        }
        ArgumentNullException.ThrowIfNull(sourceSide);
        ArgumentNullException.ThrowIfNull(cutEdges);
        var sourceSideCopy = new List<string>();

        foreach (var label in sourceSide)
        {
            if (string.IsNullOrWhiteSpace(label))
            {
                throw new ArgumentException("Nhãn đỉnh không được để trống.", nameof(sourceSide));
            }
            sourceSideCopy.Add(label);
        }

        if (sourceSideCopy.Count == 0)
        {
            throw new ArgumentException("Tập đỉnh nguồn cần không rỗng", nameof(sourceSide));
        }

        var cutEdgesCopy = new List<(string From, string To, double Capacity)>();
        foreach (var edge in cutEdges)
        {
            if (string.IsNullOrWhiteSpace(edge.From) || string.IsNullOrWhiteSpace(edge.To))
            {
                throw new ArgumentException("Nhãn đỉnh của cạnh không được để trống.", nameof(cutEdges));
            }
            if (!double.IsFinite(edge.Capacity) || edge.Capacity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cutEdges));
            }
            cutEdgesCopy.Add(edge);
        }

        this.maxFlow = maxFlow;
        this.sourceSide = sourceSideCopy;
        this.cutEdges = cutEdgesCopy;
        SourceSide = this.sourceSide.AsReadOnly();
        CutEdges = this.cutEdges.AsReadOnly();
    }

    public override string GetSummary()
    {
        var sourceText = string.Join(", ", sourceSide);
        var edges = cutEdges.Select(p => $"{p.From} -> {p.To} ({p.Capacity.ToString("0.##", CultureInfo.InvariantCulture)})");
        var cutEdgesList = cutEdges.Count == 0 ? "Không có cung cắt" : string.Join(", ", edges);
        var total = cutEdges.Sum(p => p.Capacity);

        return $"Luồng cực đại: {maxFlow.ToString("0.##", CultureInfo.InvariantCulture)}\nS = {sourceText}\nCác cung cắt: {cutEdgesList}\nTổng sức chứa của lát cắt: {total.ToString("0.##", CultureInfo.InvariantCulture)}";
    }
}
