using GraphAlgorithmFramework.Core.Algorithms;
using GraphAlgorithmFramework.Core.Graphs;
using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Tests.Core;

public sealed class AStarAlgorithmTests
{
    private static Graph CreateHeuristicGraph()
    {
        var graph = new Graph("Weighted", isDirected: false, isWeighted: true);
        graph.AddVertex("S", 110, 250);
        graph.AddVertex("A", 250, 250);
        graph.AddVertex("B", 110, 390);
        graph.AddVertex("C", 110, 110);
        graph.AddVertex("G", 810, 250);
        graph.AddEdge("S", "A", 1);
        graph.AddEdge("S", "B", 2);
        graph.AddEdge("A", "C", 1);
        graph.AddEdge("A", "G", 3);
        graph.AddEdge("C", "G", 2);
        graph.AddEdge("B", "G", 1);
        return graph;
    }

    [Fact]
    public void Run_ScaledHeuristic_FindsShortestPath()
    {
        // Given
        var graph = CreateHeuristicGraph();
        var astar = new AStarAlgorithm();

        // When
        var outcome = astar.Run(graph, new RunParameters("S", "G"));
        var result = Assert.IsType<PathResult>(outcome.Result);
        var lines = outcome.Steps.Select(s => s.PseudocodeLineIndex).ToArray();

        // Then
        Assert.Equal("A*", astar.Name);
        Assert.True(astar.RequiresTarget);
        Assert.True(result.Found);
        Assert.Equal(new[] { "S", "B", "G" }, result.Path);
        Assert.Equal(3, result.TotalWeight);
        Assert.Equal(0, lines[0]);
        Assert.Equal(8, lines[^1]);
    }

    [Fact]
    public void Run_CoincidentVertices_FindsShortestPath()
    {
        // Given
        var graph = new Graph("Weighted", isDirected: false, isWeighted: true);
        graph.AddVertex("A", 0, 0);
        graph.AddVertex("B", 0, 0);
        graph.AddVertex("C", 3, 4);
        graph.AddEdge("A", "B", 1);
        graph.AddEdge("B", "C", 2);
        graph.AddEdge("A", "C", 10);
        var astar = new AStarAlgorithm();
        // When
        var outcome = astar.Run(graph, new RunParameters("A", "C"));
        var result = Assert.IsType<PathResult>(outcome.Result);
        // Then
        Assert.True(result.Found);
        Assert.Equal(new[] { "A", "B", "C" }, result.Path);
        Assert.Equal(3, result.TotalWeight);
        Assert.DoesNotContain(outcome.Steps, line => line.Explanation.Contains("NaN"));
    }

    [Fact]
    public void ValidateInput_RejectsNegativeWeight()
    {
        // Given
        var graph = new Graph("Tày", isDirected: true, isWeighted: true);
        graph.AddVertex("A", 0, 0);
        graph.AddVertex("B", 1, 1);
        graph.AddEdge("A", "B", -1);
        var astar = new AStarAlgorithm();
        // When

        // Then
        Assert.Throws<RunRuleException>(
            () => astar.ValidateInput(graph, new RunParameters("A", "B"))
        );
    }
}
