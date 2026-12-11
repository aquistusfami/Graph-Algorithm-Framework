using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Tests.Core;

public sealed class StepChangeTests
{
    [Fact]
    public void VertexStatusChange_ApplyAndUndo_RestoresStatus()
    {
        // Given
        var state = new RunState(new[] { "A" });
        var change = new VertexStatusChange("A", VertexStatus.Unvisited, VertexStatus.Visiting);
        // When
        change.Apply(state);
        // Then
        Assert.Equal(VertexStatus.Visiting, state.VertexStatuses["A"]);

        // When
        change.Undo(state);
        // Then
        Assert.Equal(VertexStatus.Unvisited, state.VertexStatuses["A"]);

        // Then
        Assert.Throws<ArgumentNullException>(
            () => new VertexStatusChange(null!, VertexStatus.Unvisited, VertexStatus.Visiting)
        );
        Assert.Throws<ArgumentException>(
            () => new VertexStatusChange("   ", VertexStatus.Unvisited, VertexStatus.Visiting)
        );
        Assert.Throws<ArgumentNullException>(
            () => change.Apply(null!)
        );
        Assert.Throws<ArgumentNullException>(
            () => change.Undo(null!)
        );
    }

    [Fact]
    public void VertexNoteChange_ApplyAndUndo_HandlesNullAndValue()
    {
        // Given
        var state = new RunState(new[] { "A" });
        var add = new VertexNoteChange("A", null, "#1");
        var update = new VertexNoteChange("A", "#1", "#2");
        // When
        add.Apply(state);
        update.Apply(state);
        // Then
        Assert.Equal("#2", state.VertexNotes["A"]);

        // When
        update.Undo(state);
        // Then
        Assert.Equal("#1", state.VertexNotes["A"]);

        // When
        add.Undo(state);
        // Then
        Assert.False(state.VertexNotes.ContainsKey("A"));

        // Then
        Assert.Throws<ArgumentNullException>(
            () => new VertexNoteChange(null!, "A", "B")
        );
        Assert.Throws<ArgumentException>(
            () => new VertexNoteChange("   ", "A", "B")
        );
        Assert.Throws<ArgumentNullException>(
            () => add.Apply(null!)
        );
        Assert.Throws<ArgumentNullException>(
            () => add.Undo(null!)
        );
    }

    [Fact]
    public void HighlightedEdgeChange_ApplyAndUndo_RestoresEdge()
    {
        // Given
        var state = new RunState(new[] { "A", "B" });
        var change = new HighlightedEdgeChange(null, ("A", "B"));

        // When
        change.Apply(state);
        // Then
        Assert.Equal(("A", "B"), state.HighlightedEdge);

        // When
        change.Undo(state);
        // Then
        Assert.Null(state.HighlightedEdge);

        Assert.Throws<ArgumentNullException>(() => change.Apply(null!));
        Assert.Throws<ArgumentNullException>(() => change.Undo(null!));
    }

    [Fact]
    public void StructureNameChange_ApplyAndUndo_RestoresName()
    {
        // Given
        var state = new RunState(new[] { "A" });
        var change = new StructureNameChange(string.Empty, "Hàng đợi (Queue)");

        // When
        change.Apply(state);
        // Then
        Assert.Equal("Hàng đợi (Queue)", state.StructureName);

        // When
        change.Undo(state);
        // Then
        Assert.Equal(string.Empty, state.StructureName);

        Assert.Throws<ArgumentNullException>(() => new StructureNameChange(null!, "Queue"));
        Assert.Throws<ArgumentNullException>(() => new StructureNameChange(string.Empty, null!));
        Assert.Throws<ArgumentNullException>(() => change.Apply(null!));
        Assert.Throws<ArgumentNullException>(() => change.Undo(null!));
    }

    [Fact]
    public void StructureItemChange_InsertAndRemove_RestoreOrder()
    {
        // Given
        var state = new RunState(new[] { "A" });
        state.InsertItem(0, "A");
        state.InsertItem(1, "C");
        var insertMid = new StructureItemChange(StructureOperation.Insert, 1, "B");
        var removeMid = new StructureItemChange(StructureOperation.Remove, 1, "B");

        // When
        insertMid.Apply(state);
        // Then
        Assert.Equal(new[] { "A", "B", "C" }, state.StructureContents);

        // When
        insertMid.Undo(state);
        // Then
        Assert.Equal(new[] { "A", "C" }, state.StructureContents);

        // When
        insertMid.Apply(state);
        removeMid.Apply(state);
        // Then
        Assert.Equal(new[] { "A", "C" }, state.StructureContents);

        // When
        removeMid.Undo(state);
        // Then
        Assert.Equal(new[] { "A", "B", "C" }, state.StructureContents);
    }

    [Fact]
    public void StructureItemChange_RejectsMismatchAndInvalidArguments()
    {
        // Given
        var state = new RunState(new[] { "A" });
        state.InsertItem(0, "A");
        var wrongRemove = new StructureItemChange(StructureOperation.Remove, 0, "Z");
        var wrongInsert = new StructureItemChange(StructureOperation.Insert, 0, "Z");

        // When / Then
        Assert.Throws<ArgumentException>(() => wrongRemove.Apply(state));
        Assert.Throws<ArgumentException>(() => wrongInsert.Undo(state));
        Assert.Throws<ArgumentNullException>(() => wrongRemove.Apply(null!));
        Assert.Throws<ArgumentNullException>(() => wrongInsert.Undo(null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StructureItemChange((StructureOperation)99, 0, "A"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StructureItemChange(StructureOperation.Insert, -1, "A"));
        Assert.Throws<ArgumentNullException>(() => new StructureItemChange(StructureOperation.Insert, 0, null!));
    }
}
