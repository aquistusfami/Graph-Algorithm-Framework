using GraphAlgorithmFramework.Core.Algorithms;
using GraphAlgorithmFramework.Core.Graphs;
using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Tests.Core;

public sealed class DfsAlgorithmTests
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
    public void Run_UndirectedGraph_VisitsInDfsOrderAndMatchesPseudocodeLines()
    {
        // Given
        var graph = CreateUndirectedSample();
        var dfs = new DfsAlgorithm();
        var parameters = new RunParameters("A", "Z"); // Target được bỏ qua khi RequiresTarget == false

        // When
        var outcome = dfs.Run(graph, parameters);
        var result = Assert.IsType<TraversalResult>(outcome.Result);
        var lines = outcome.Steps.Select(s => s.PseudocodeLineIndex).ToArray();

        // Then
        Assert.Equal("DFS", dfs.Name);
        Assert.False(dfs.RequiresTarget);
        Assert.Equal(new[] { "A", "B", "D", "C" }, result.VisitOrder);
        Assert.Equal(
            new[] { 0, 1, 3, 4, 1, 3, 3, 4, 1, 3, 5, 5, 3, 4, 1, 3, 5, 5 },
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
        var dfs = new DfsAlgorithm();

        // When
        var outcome = dfs.Run(graph, new RunParameters("A", null));
        var result = Assert.IsType<TraversalResult>(outcome.Result);

        // Then
        Assert.Equal(new[] { "A", "B" }, result.VisitOrder);
    }

    [Fact]
    public void RunSession_ForwardAndBackwardRoundTrip_TracksCallStackAndRestoresStepZero()
    {
        // Given
        var graph = CreateUndirectedSample();
        var session = new RunSession(graph, new DfsAlgorithm(), new RunParameters("A", null), 1);
        var sawDeepStack = false;

        // When (tiến hết từ mốc 0 tới mốc n, kiểm tra Call Stack đạt đỉnh [A, B, D])
        while (session.CanNext())
        {
            session.Next();
            if (session.RunState.StructureContents.SequenceEqual(new[] { "A", "B", "D" }))
            {
                sawDeepStack = true;
            }
        }

        // Then
        Assert.True(sawDeepStack);
        Assert.Equal(session.TotalSteps, session.Position);
        Assert.Equal("Ngăn xếp gọi (Call Stack)", session.RunState.StructureName);
        Assert.Empty(session.RunState.StructureContents);
        Assert.Null(session.RunState.HighlightedEdge);
        Assert.Equal(VertexStatus.Finished, session.RunState.VertexStatuses["A"]);
        Assert.Equal(VertexStatus.Finished, session.RunState.VertexStatuses["B"]);
        Assert.Equal(VertexStatus.Finished, session.RunState.VertexStatuses["C"]);
        Assert.Equal(VertexStatus.Finished, session.RunState.VertexStatuses["D"]);
        Assert.Equal(VertexStatus.Unvisited, session.RunState.VertexStatuses["E"]);
        Assert.Equal("#1", session.RunState.VertexNotes["A"]);
        Assert.Equal("#2", session.RunState.VertexNotes["B"]);
        Assert.Equal("#3", session.RunState.VertexNotes["D"]);
        Assert.Equal("#4", session.RunState.VertexNotes["C"]);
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
        var dfs = new DfsAlgorithm();
        var emptyGraph = new Graph("Empty", false, false);
        var graph = CreateUndirectedSample();

        // When / Then
        Assert.Throws<ArgumentNullException>(() => dfs.ValidateInput(null!, new RunParameters("A", null)));
        Assert.Throws<ArgumentNullException>(() => dfs.ValidateInput(graph, null!));
        Assert.Throws<RunRuleException>(() => dfs.ValidateInput(emptyGraph, new RunParameters("A", null)));
        Assert.Throws<RunRuleException>(() => dfs.ValidateInput(graph, new RunParameters("Z", null)));
    }
}
