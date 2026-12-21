using GraphAlgorithmFramework.Core.Algorithms;
using GraphAlgorithmFramework.Core.Graphs;
using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Tests.Core;

public sealed class EdmondsKarpAlgorithmTests
{
    private static Graph CreateFlowGraph()
    {
        var graph = new Graph("Luồng cực đại từ s đến t", isDirected: true, isWeighted: true);
        graph.AddVertex("s", 80, 250);
        graph.AddVertex("v1", 300, 110);
        graph.AddVertex("v2", 300, 390);
        graph.AddVertex("v3", 560, 110);
        graph.AddVertex("v4", 560, 390);
        graph.AddVertex("t", 780, 250);

        graph.AddEdge("s", "v1", 16);
        graph.AddEdge("s", "v2", 13);
        graph.AddEdge("v1", "v2", 10);
        graph.AddEdge("v2", "v1", 4);
        graph.AddEdge("v1", "v3", 12);
        graph.AddEdge("v3", "v2", 9);
        graph.AddEdge("v2", "v4", 14);
        graph.AddEdge("v4", "v3", 7);
        graph.AddEdge("v3", "t", 20);
        graph.AddEdge("v4", "t", 4);
        return graph;
    }

    [Fact]
    public void Run_ValidGraph_ReturnsMaxFlowAndMinCut()
    {
        // Given
        var graph = CreateFlowGraph();
        var ff = new EdmondsKarpAlgorithm();
        // When
        var outcome = ff.Run(graph, new RunParameters("s", "t"));
        var result = Assert.IsType<FlowResult>(outcome.Result);
        // Then
        Assert.Equal(23, result.MaxFlow);
        Assert.Equal(new[] { "s", "v1", "v2", "v4" }, result.SourceSide);
        Assert.Equal(3, result.CutEdges.Count);
        Assert.Contains(("v1", "v3", 12d), result.CutEdges);
        Assert.Contains(("v4", "v3", 7d), result.CutEdges);
        Assert.Contains(("v4", "t", 4d), result.CutEdges);
        Assert.Equal(result.MaxFlow, result.CutEdges.Sum(edge => edge.Capacity));
        Assert.NotEmpty(outcome.Steps);
    }

    [Fact]
    public void Run_ReverseResidualEdge_CancelsFlow()
    {
        // Given
        var graph = new Graph("Rút luồng", isDirected: true, isWeighted: true);
        string[] labels = ["S", "A", "C", "B", "D", "E", "T"];
        foreach (var label in labels)
        {
            graph.AddVertex(label, 0, 0);
        }
        graph.AddEdge("S", "A", 1);
        graph.AddEdge("A", "B", 1);
        graph.AddEdge("B", "T", 1);
        graph.AddEdge("S", "C", 1);
        graph.AddEdge("C", "B", 1);
        graph.AddEdge("A", "D", 1);
        graph.AddEdge("D", "E", 1);
        graph.AddEdge("E", "T", 1);

        // When
        var outcome = new EdmondsKarpAlgorithm().Run(graph, new RunParameters("S", "T"));
        var result = Assert.IsType<FlowResult>(outcome.Result);
        var state = new RunState(labels);
        var edge = ("A", "B");
        var wasSaturated = false;
        foreach (var step in outcome.Steps)
        {
            step.Execute(state);
            wasSaturated |= state.EdgeNotes.GetValueOrDefault(edge) == "1/1";
        }

        // Then
        Assert.True(wasSaturated);
        Assert.Equal("0/1", state.EdgeNotes[edge]);
        Assert.Equal(2, result.MaxFlow);
        Assert.Equal(result.MaxFlow, result.CutEdges.Sum(e => e.Capacity));
    }

    [Fact]
    public void Run_UnreachableTarget_ReturnsZeroFlow()
    {
        // Given
        var graph = new Graph("Đích cô lập", isDirected: true, isWeighted: true);
        graph.AddVertex("S", 0, 0);
        graph.AddVertex("A", 10, 0);
        graph.AddVertex("T", 20, 0);
        graph.AddEdge("S", "A", 5);

        // When
        var outcome = new EdmondsKarpAlgorithm().Run(graph, new RunParameters("S", "T"));
        var result = Assert.IsType<FlowResult>(outcome.Result);

        // Then
        Assert.Equal(0, result.MaxFlow);
        Assert.Equal(new[] { "A", "S" }, result.SourceSide);
        Assert.Empty(result.CutEdges);
        Assert.NotEmpty(outcome.Steps);
    }

    [Fact]
    public void ValidateInput_RejectsInvalidArguments()
    {
        // Given
        var algorithm = new EdmondsKarpAlgorithm();
        var graph = CreateFlowGraph();
        var parameters = new RunParameters("s", "t");
        var empty = new Graph("Empty", isDirected: true, isWeighted: true);
        var undirected = new Graph("Undirected", isDirected: false, isWeighted: true);
        var unweighted = new Graph("Unweighted", isDirected: true, isWeighted: false);
        var negative = new Graph("Negative", isDirected: true, isWeighted: true);
        foreach (var sample in new[] { undirected, unweighted, negative })
        {
            sample.AddVertex("s", 0, 0);
            sample.AddVertex("t", 10, 0);
        }
        negative.AddEdge("s", "t", -1);

        // When / Then
        Assert.Throws<RunRuleException>(() => algorithm.ValidateInput(empty, parameters));
        Assert.Throws<RunRuleException>(() => algorithm.ValidateInput(undirected, parameters));
        Assert.Throws<RunRuleException>(() => algorithm.ValidateInput(unweighted, parameters));
        Assert.Throws<RunRuleException>(() => algorithm.ValidateInput(negative, parameters));
        Assert.Throws<RunRuleException>(() => algorithm.ValidateInput(graph, new RunParameters("s", "s")));
        Assert.Throws<RunRuleException>(() => algorithm.ValidateInput(graph, new RunParameters("Z", "t")));
        Assert.Throws<RunRuleException>(() => algorithm.ValidateInput(graph, new RunParameters("s", "Z")));
        Assert.Throws<RunRuleException>(() => algorithm.ValidateInput(graph, new RunParameters("s", null)));
    }
}
