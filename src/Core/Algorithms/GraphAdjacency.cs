using GraphAlgorithmFramework.Core.Graphs;

namespace GraphAlgorithmFramework.Core.Algorithms;

internal static class GraphAdjacency
{
    public static IReadOnlyList<(string Neighbor, double Weight)> GetNeighbors(
        IReadOnlyGraph graph,
        string vertexLabel
    )
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(vertexLabel);

        var result = new List<(string Neighbor, double Weight)>();
        foreach (var edge in graph.Edges)
        {
            if (edge.From.Label == vertexLabel)
            {
                result.Add((edge.To.Label, edge.Weight));
            }
            else if (!graph.IsDirected && edge.To.Label == vertexLabel)
            {
                result.Add((edge.From.Label, edge.Weight));
            }
        }

        result.Sort((a, b) => StringComparer.Ordinal.Compare(a.Neighbor, b.Neighbor));
        return result;
    }
}
