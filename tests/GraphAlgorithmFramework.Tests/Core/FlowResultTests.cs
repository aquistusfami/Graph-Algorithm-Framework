using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Tests.Core;

public sealed class FlowResultTests
{
    [Fact]
    public void Constructor_CopiesInputCollections()
    {
        // Given
        double maxFlow = 5;
        var sourceSide = new List<string>(["S", "A"]);
        var cutEdges = new List<(string From, string To, double Capacity)>([("S", "B", 3), ("A", "T", 2)]);
        var result = new FlowResult(maxFlow, sourceSide, cutEdges);
        // When
        sourceSide.Clear();
        cutEdges.Clear();
        // Then
        Assert.Equal(5, result.MaxFlow);
        Assert.Equal(new[] { "S", "A" }, result.SourceSide);
        Assert.Equal(new[] { ("S", "B", 3d), ("A", "T", 2d) }, result.CutEdges);
    }

    [Fact]
    public void Constructor_RejectsInvalidArguments()
    {
        // Given
        double maxFlow = 5;
        var sourceSide = new List<string>(["S", "A"]);
        var cutEdges = new List<(string From, string To, double Capacity)>([("S", "B", 3), ("A", "T", 2)]);
        // When

        // Then
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new FlowResult(-1, sourceSide, cutEdges)
        );

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new FlowResult(double.NaN, sourceSide, cutEdges)
        );

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new FlowResult(double.PositiveInfinity, sourceSide, cutEdges)
        );

        Assert.Throws<ArgumentNullException>(
            () => new FlowResult(maxFlow, null!, cutEdges)
        );

        Assert.Throws<ArgumentNullException>(
            () => new FlowResult(maxFlow, sourceSide, null!)
        );

        Assert.Throws<ArgumentException>(
            () => new FlowResult(maxFlow, [], cutEdges)
        );

        Assert.Throws<ArgumentException>(
            () => new FlowResult(maxFlow, [" "], cutEdges)
        );

        Assert.Throws<ArgumentException>(
            () => new FlowResult(maxFlow, sourceSide, [(" ", "B", 3)])
        );

        Assert.Throws<ArgumentException>(
            () => new FlowResult(maxFlow, sourceSide, [("A", " ", 3)])
        );

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new FlowResult(maxFlow, sourceSide, [("A", "B", double.NaN)])
        );
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new FlowResult(maxFlow, sourceSide, [("A", "B", -1)])
        );
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new FlowResult(maxFlow, sourceSide, [("A", "B", double.PositiveInfinity)])
        );
    }

    [Fact]
    public void GetSummary_ReturnsFlowAndMinCut()
    {
        // Given
        var result = new FlowResult(5, ["S", "A"], [("S", "B", 3), ("A", "T", 2)]);

        // When
        var summary = result.GetSummary();

        // Then
        Assert.Contains("Luồng cực đại: 5", summary);
        Assert.Contains("S = S, A", summary);
        Assert.Contains("Các cung cắt: S -> B (3), A -> T (2)", summary);
        Assert.Contains("Tổng sức chứa của lát cắt: 5", summary);
    }
}
