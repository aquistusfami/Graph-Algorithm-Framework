using GraphAlgorithmFramework.Core.Algorithms;
using GraphAlgorithmFramework.Core.Graphs;
using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Tests.Core;

public sealed class BfsAlgorithmTests
{
    private static Graph CreateUndirectedSample()
    {
        var graph = new Graph("Sample", isDirected: false, isWeighted: false);
        graph.AddVertex("A", 0, 0);
        graph.AddVertex("B", 10, 0);
        graph.AddVertex("C", 0, 10);
        graph.AddVertex("D", 20, 0);
        graph.AddVertex("E", 30, 30); // đỉnh cô lập
        graph.AddEdge("A", "C", 1);
        graph.AddEdge("A", "B", 1);
        graph.AddEdge("B", "D", 1);
        return graph;
    }

    [Fact]
    public void Run_UndirectedGraph_VisitsInBfsOrderAndMatchesPseudocodeLines()
    {
        // Given
        var graph = CreateUndirectedSample();
        var bfs = new BfsAlgorithm();
        var parameters = new RunParameters("A", "Z"); // Target được bỏ qua khi RequiresTarget == false

        // When
        var outcome = bfs.Run(graph, parameters);
        var result = Assert.IsType<TraversalResult>(outcome.Result);
        var lines = outcome.Steps.Select(s => s.PseudocodeLineIndex).ToArray();

        // Then
        Assert.Equal("BFS", bfs.Name);
        Assert.False(bfs.RequiresTarget);
        Assert.Equal(new[] { "A", "B", "C", "D" }, result.VisitOrder);
        Assert.Equal(
            new[] { 0, 2, 4, 5, 4, 5, 6, 2, 4, 4, 5, 6, 2, 4, 6, 2, 4, 6 },
            lines);
    }

    [Fact]
    public void Run_DirectedGraph_RespectsEdgeDirection()
    {
        // Given
        var graph = new Graph("Directed", isDirected: true, isWeighted: false);
        graph.AddVertex("A", 0, 0);
        graph.AddVertex("B", 10, 0);
        graph.AddVertex("C", 20, 0);
        graph.AddEdge("A", "B", 1);
        graph.AddEdge("C", "A", 1);
        var bfs = new BfsAlgorithm();

        // When
        var outcome = bfs.Run(graph, new RunParameters("A", null));
        var result = Assert.IsType<TraversalResult>(outcome.Result);

        // Then
        Assert.Equal(new[] { "A", "B" }, result.VisitOrder);
    }

    [Fact]
    public void RunSession_ForwardAndBackwardRoundTrip_RestoresStepZero()
    {
        // Given
        var graph = CreateUndirectedSample();
        var session = new RunSession(graph, new BfsAlgorithm(), new RunParameters("A", null), 1);

        // When (tiến hết từ mốc 0 tới mốc n)
        while (session.CanNext())
        {
            session.Next();
        }

        // Then
        Assert.Equal(session.TotalSteps, session.Position);
        Assert.Equal("Hàng đợi (Queue)", session.RunState.StructureName);
        Assert.Empty(session.RunState.StructureContents);
        Assert.Null(session.RunState.HighlightedEdge);
        Assert.Equal(VertexStatus.Finished, session.RunState.VertexStatuses["A"]);
        Assert.Equal(VertexStatus.Finished, session.RunState.VertexStatuses["B"]);
        Assert.Equal(VertexStatus.Finished, session.RunState.VertexStatuses["C"]);
        Assert.Equal(VertexStatus.Finished, session.RunState.VertexStatuses["D"]);
        Assert.Equal(VertexStatus.Unvisited, session.RunState.VertexStatuses["E"]);
        Assert.Equal("#1", session.RunState.VertexNotes["A"]);
        Assert.Equal("#2", session.RunState.VertexNotes["B"]);
        Assert.Equal("#3", session.RunState.VertexNotes["C"]);
        Assert.Equal("#4", session.RunState.VertexNotes["D"]);
        Assert.False(session.RunState.VertexNotes.ContainsKey("E"));

        // When (lùi hết từ mốc n về mốc 0)
        while (session.CanPrevious())
        {
            session.Previous();
        }

        // Then
        Assert.Equal(0, session.Position);
        Assert.Equal(string.Empty, session.RunState.StructureName);
        Assert.Empty(session.RunState.StructureContents);
        Assert.Null(session.RunState.HighlightedEdge);
        Assert.Empty(session.RunState.VertexNotes);
        Assert.All(session.RunState.VertexStatuses.Values, s => Assert.Equal(VertexStatus.Unvisited, s));
    }

    [Fact]
    public void ValidateInput_RejectsInvalidArguments()
    {
        // Given
        var bfs = new BfsAlgorithm();
        var emptyGraph = new Graph("Empty", false, false);
        var graph = CreateUndirectedSample();

        // When / Then
        Assert.Throws<ArgumentNullException>(() => bfs.ValidateInput(null!, new RunParameters("A", null)));
        Assert.Throws<ArgumentNullException>(() => bfs.ValidateInput(graph, null!));
        Assert.Throws<RunRuleException>(() => bfs.ValidateInput(emptyGraph, new RunParameters("A", null)));
        Assert.Throws<RunRuleException>(() => bfs.ValidateInput(graph, new RunParameters("Z", null)));
    }
}
