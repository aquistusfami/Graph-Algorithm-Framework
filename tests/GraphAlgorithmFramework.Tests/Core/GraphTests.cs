using GraphAlgorithmFramework.Core.Graphs;

namespace GraphAlgorithmFramework.Tests.Core;

public sealed class GraphTests
{
    [Fact]
    public void AddVertex_TrimsLabelAndRejectsDuplicateOrBlank()
    {
        var graph = new Graph("G", false, false);
        graph.AddVertex(" A ", 1, 2);

        Assert.Equal("A", Assert.Single(graph.Vertices).Label);
        Assert.Throws<GraphRuleException>(() => graph.AddVertex(" A ", 3, 4));
        Assert.Throws<GraphRuleException>(() => graph.AddVertex("   ", 3, 4));
    }

    [Fact]
    public void AddVertex_AutoLabel_DoesNotCollideAfterRemoval()
    {
        var graph = new Graph("G", false, false);
        var v1 = graph.AddVertex(0, 0);
        graph.AddVertex(1, 1);
        graph.RemoveVertex(v1);

        Assert.Equal("V1", graph.AddVertex(2, 2));
        Assert.Equal("V3", graph.AddVertex(3, 3));
    }

    [Fact]
    public void VertexCoordinates_RejectsNonFiniteAndKeepsOldPosition()
    {
        var graph = new Graph("G", false, false);
        Assert.Throws<GraphRuleException>(() => graph.AddVertex("A", double.NaN, 0));

        graph.AddVertex("A", 1, 2);
        Assert.Throws<GraphRuleException>(() => graph.MoveVertex("A", 0, double.PositiveInfinity));

        var vertex = Assert.Single(graph.Vertices);
        Assert.Equal(1, vertex.X);
        Assert.Equal(2, vertex.Y);
    }

    [Fact]
    public void RemoveVertex_RemovesOnlyIncidentEdges()
    {
        var graph = new Graph("G", isDirected: true, isWeighted: false);
        graph.AddVertex("A", 0, 0);
        graph.AddVertex("B", 1, 1);
        graph.AddVertex("C", 2, 2);
        graph.AddEdge("A", "B", 1);
        graph.AddEdge("B", "C", 1);
        graph.AddEdge("A", "C", 1);

        graph.RemoveVertex("B");

        var edge = Assert.Single(graph.Edges);
        Assert.Equal("A", edge.From.Label);
        Assert.Equal("C", edge.To.Label);
    }

    [Fact]
    public void UndirectedGraph_TreatsReverseEdgeAsSame()
    {
        var graph = new Graph("G", isDirected: false, isWeighted: false);
        graph.AddVertex("A", 0, 0);
        graph.AddVertex("B", 1, 1);
        graph.AddEdge("A", "B", 1);

        Assert.Throws<GraphRuleException>(() => graph.AddEdge("B", "A", 1));

        graph.RemoveEdge("B", "A");
        Assert.Empty(graph.Edges);
    }

    [Fact]
    public void DirectedGraph_SeparatesOppositeDirections()
    {
        var graph = new Graph("G", isDirected: true, isWeighted: false);
        graph.AddVertex("A", 0, 0);
        graph.AddVertex("B", 1, 1);
        graph.AddEdge("A", "B", 1);
        graph.AddEdge("B", "A", 1);

        Assert.Throws<GraphRuleException>(() => graph.AddEdge("A", "B", 1));

        graph.RemoveEdge("B", "A");
        var edge = Assert.Single(graph.Edges);
        Assert.Equal("A", edge.From.Label);
        Assert.Equal("B", edge.To.Label);
    }

    [Fact]
    public void AddEdge_RejectsSelfLoopAndMissingVertex()
    {
        var graph = new Graph("G", false, false);
        graph.AddVertex("A", 0, 0);

        Assert.Throws<GraphRuleException>(() => graph.AddEdge("A", "A", 1));
        Assert.Throws<GraphRuleException>(() => graph.AddEdge("A", "Z", 1));
    }

    [Fact]
    public void EdgeWeight_EnforcesWeightedAndUnweightedRules()
    {
        var weighted = new Graph("W", false, isWeighted: true);
        weighted.AddVertex("A", 0, 0);
        weighted.AddVertex("B", 1, 1);
        weighted.AddEdge("A", "B", 2.5);
        weighted.SetEdgeWeight("B", "A", -3);
        Assert.Equal(-3, Assert.Single(weighted.Edges).Weight);
        Assert.Throws<GraphRuleException>(() => weighted.SetEdgeWeight("A", "B", double.NaN));

        var unweighted = new Graph("U", false, isWeighted: false);
        unweighted.AddVertex("A", 0, 0);
        unweighted.AddVertex("B", 1, 1);
        unweighted.AddEdge("A", "B", 99);
        Assert.Equal(1, Assert.Single(unweighted.Edges).Weight);
        Assert.Throws<GraphRuleException>(() => unweighted.SetEdgeWeight("A", "B", 2));
    }
}
