using GraphAlgorithmFramework.Core.Algorithms;
using GraphAlgorithmFramework.Core.Graphs;
using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Tests.Core;

public sealed class DijkstraAlgorithmTests
{
    private static Graph CreateRelaxationGraph()
    {
        // A -> B (10), A -> C (2), C -> B (3) cập nhật B xuống 5 (để lại bản ghi cũ B=10 trong PQ),
        // B -> D (6) cho d[D]=11 > 10 nên (B, 10) được lấy ra trước D và bị bỏ qua ở dòng 3.
        var graph = new Graph("Weighted", isDirected: true, isWeighted: true);
        graph.AddVertex("A", 0, 0);
        graph.AddVertex("B", 10, 0);
        graph.AddVertex("C", 0, 10);
        graph.AddVertex("D", 20, 0);
        graph.AddVertex("E", 30, 30); // đỉnh cô lập
        graph.AddEdge("A", "B", 10);
        graph.AddEdge("A", "C", 2);
        graph.AddEdge("C", "B", 3);
        graph.AddEdge("B", "D", 6);
        return graph;
    }

    [Fact]
    public void Run_WeightedGraph_FindsShortestPathAndSkipsStalePqEntry()
    {
        // Given
        var graph = CreateRelaxationGraph();
        var dijkstra = new DijkstraAlgorithm();

        // When
        var outcome = dijkstra.Run(graph, new RunParameters("A", "D"));
        var result = Assert.IsType<PathResult>(outcome.Result);
        var lines = outcome.Steps.Select(s => s.PseudocodeLineIndex).ToArray();

        // Then
        Assert.Equal("Dijkstra", dijkstra.Name);
        Assert.True(dijkstra.RequiresTarget);
        Assert.True(result.Found);
        Assert.Equal(new[] { "A", "C", "B", "D" }, result.Path);
        Assert.Equal(11, result.TotalWeight);
        Assert.Contains(3, lines); // xác nhận có nhánh bỏ qua bản ghi cũ trong PQ
        Assert.Equal(0, lines[0]);
        Assert.Equal(8, lines[^1]);
    }

    [Fact]
    public void Run_UnreachableTarget_ReturnsNotFound()
    {
        // Given
        var graph = CreateRelaxationGraph();
        var dijkstra = new DijkstraAlgorithm();

        // When
        var outcome = dijkstra.Run(graph, new RunParameters("A", "E"));
        var result = Assert.IsType<PathResult>(outcome.Result);

        // Then
        Assert.False(result.Found);
        Assert.Empty(result.Path);
        Assert.Contains("Không tìm thấy", result.GetSummary());
    }

    [Fact]
    public void Run_SourceEqualsTarget_ReturnsZeroWeightPath()
    {
        // Given
        var graph = CreateRelaxationGraph();
        var dijkstra = new DijkstraAlgorithm();

        // When
        var outcome = dijkstra.Run(graph, new RunParameters("A", "A"));
        var result = Assert.IsType<PathResult>(outcome.Result);

        // Then
        Assert.True(result.Found);
        Assert.Equal(new[] { "A" }, result.Path);
        Assert.Equal(0, result.TotalWeight);
    }

    [Fact]
    public void RunSession_ForwardAndBackwardRoundTrip_MarksOnPathAndRestoresStepZero()
    {
        // Given
        var graph = CreateRelaxationGraph();
        var session = new RunSession(graph, new DijkstraAlgorithm(), new RunParameters("A", "D"), 1);

        // When (tiến từ 0 tới n)
        while (session.CanNext())
        {
            session.Next();
        }

        // Then
        Assert.Equal(session.TotalSteps, session.Position);
        Assert.Equal("Hàng đợi ưu tiên (PQ)", session.RunState.StructureName);
        Assert.Null(session.RunState.HighlightedEdge);
        Assert.Equal(VertexStatus.OnPath, session.RunState.VertexStatuses["A"]);
        Assert.Equal(VertexStatus.OnPath, session.RunState.VertexStatuses["C"]);
        Assert.Equal(VertexStatus.OnPath, session.RunState.VertexStatuses["B"]);
        Assert.Equal(VertexStatus.OnPath, session.RunState.VertexStatuses["D"]);
        Assert.Equal(VertexStatus.Unvisited, session.RunState.VertexStatuses["E"]);
        Assert.Equal("d = 0", session.RunState.VertexNotes["A"]);
        Assert.Equal("d = 2", session.RunState.VertexNotes["C"]);
        Assert.Equal("d = 5", session.RunState.VertexNotes["B"]);
        Assert.Equal("d = 11", session.RunState.VertexNotes["D"]);
        Assert.Equal("d = inf", session.RunState.VertexNotes["E"]);

        // When (lùi hết về mốc 0)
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
    public void ValidateInput_RejectsInvalidArgumentsAndNegativeWeight()
    {
        // Given
        var dijkstra = new DijkstraAlgorithm();
        var emptyGraph = new Graph("Empty", isDirected: false, isWeighted: true);
        var graph = CreateRelaxationGraph();
        var negativeGraph = new Graph("Negative", isDirected: true, isWeighted: true);
        negativeGraph.AddVertex("A", 0, 0);
        negativeGraph.AddVertex("B", 10, 0);
        negativeGraph.AddEdge("A", "B", -1);

        // When / Then
        Assert.Throws<ArgumentNullException>(() => dijkstra.ValidateInput(null!, new RunParameters("A", "B")));
        Assert.Throws<ArgumentNullException>(() => dijkstra.ValidateInput(graph, null!));
        Assert.Throws<RunRuleException>(() => dijkstra.ValidateInput(emptyGraph, new RunParameters("A", "B")));
        Assert.Throws<RunRuleException>(() => dijkstra.ValidateInput(graph, new RunParameters("Z", "B")));
        Assert.Throws<RunRuleException>(() => dijkstra.ValidateInput(graph, new RunParameters("A", null)));
        Assert.Throws<RunRuleException>(() => dijkstra.ValidateInput(graph, new RunParameters("A", "Z")));
        Assert.Throws<RunRuleException>(() => dijkstra.ValidateInput(negativeGraph, new RunParameters("A", "B")));
    }
}
