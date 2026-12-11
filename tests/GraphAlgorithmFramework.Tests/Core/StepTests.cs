using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Tests.Core;

public sealed class StepTests
{
    [Fact]
    public void ExecuteAndUndo_AppliesForwardAndReversesInOrder()
    {
        // Given
        var state = new RunState(new[] { "A", "B" });
        var step = new Step(
            number: 1,
            pseudocodeLineIndex: 0,
            explanation: "Khởi tạo hàng đợi và đưa A, B vào cuối.",
            changes: new StepChange[]
            {
                new StructureNameChange(string.Empty, "Hàng đợi (Queue)"),
                new VertexStatusChange("A", VertexStatus.Unvisited, VertexStatus.Queued),
                new VertexNoteChange("A", null, "#1"),
                new HighlightedEdgeChange(null, ("A", "B")),
                new StructureItemChange(StructureOperation.Insert, 0, "A"),
                new StructureItemChange(StructureOperation.Insert, 1, "B")
            });

        // When
        step.Execute(state);

        // Then
        Assert.Equal(1, step.Number);
        Assert.Equal(0, step.PseudocodeLineIndex);
        Assert.Equal("Hàng đợi (Queue)", state.StructureName);
        Assert.Equal(VertexStatus.Queued, state.VertexStatuses["A"]);
        Assert.Equal("#1", state.VertexNotes["A"]);
        Assert.Equal(("A", "B"), state.HighlightedEdge);
        Assert.Equal(new[] { "A", "B" }, state.StructureContents);

        // When (Undo phải chạy ngược từ cuối về đầu, nếu chạy xuôi sẽ nổ ở Insert(1, "B"))
        step.Undo(state);

        // Then
        Assert.Equal(string.Empty, state.StructureName);
        Assert.Equal(VertexStatus.Unvisited, state.VertexStatuses["A"]);
        Assert.False(state.VertexNotes.ContainsKey("A"));
        Assert.Null(state.HighlightedEdge);
        Assert.Empty(state.StructureContents);
    }

    [Fact]
    public void Constructor_CopiesChangesListAndAllowsEmptyChanges()
    {
        // Given
        var state = new RunState(new[] { "A" });
        var source = new List<StepChange>
        {
            new VertexStatusChange("A", VertexStatus.Unvisited, VertexStatus.Visiting)
        };
        var step = new Step(1, 0, "Xét đỉnh A.", source);

        // When
        source.Clear();
        step.Execute(state);

        // Then
        Assert.Equal(VertexStatus.Visiting, state.VertexStatuses["A"]);

        // Given / When / Then (bước không có thay đổi trạng thái vẫn hợp lệ)
        var noOpStep = new Step(2, 1, "Kiểm tra điều kiện lặp.", Array.Empty<StepChange>());
        noOpStep.Execute(state);
        noOpStep.Undo(state);
        Assert.Equal(VertexStatus.Visiting, state.VertexStatuses["A"]);
    }

    [Fact]
    public void ConstructorAndExecution_RejectInvalidArguments()
    {
        // Given
        var validStep = new Step(1, 0, "Hợp lệ.", Array.Empty<StepChange>());

        // When / Then
        Assert.Throws<ArgumentOutOfRangeException>(() => new Step(0, 0, "x", Array.Empty<StepChange>()));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Step(-1, 0, "x", Array.Empty<StepChange>()));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Step(1, -1, "x", Array.Empty<StepChange>()));
        Assert.Throws<ArgumentNullException>(() => new Step(1, 0, null!, Array.Empty<StepChange>()));
        Assert.Throws<ArgumentException>(() => new Step(1, 0, "   ", Array.Empty<StepChange>()));
        Assert.Throws<ArgumentNullException>(() => new Step(1, 0, "x", null!));
        Assert.Throws<ArgumentException>(() => new Step(1, 0, "x", new StepChange[] { null! }));
        Assert.Throws<ArgumentNullException>(() => validStep.Execute(null!));
        Assert.Throws<ArgumentNullException>(() => validStep.Undo(null!));
    }
}
