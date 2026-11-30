namespace GraphAlgorithmFramework.Core.Graphs;

public interface IReadOnlyGraph
{
    string Name { get; }
    bool IsDirected { get; }
    bool IsWeighted { get; }
    IReadOnlyList<Vertex> Vertices { get; }
    IReadOnlyList<Edge> Edges { get; }
    bool IsEmpty();
}
