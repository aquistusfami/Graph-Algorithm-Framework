using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Tests.Core;

public sealed class RunStateTests
{
    [Fact]
    public void Constructor_InitializesDefaultsAndRejectsInvalidLabels()
    {
        // Given
        var state = new RunState(new[] { "A", "B" });
        // When

        // Then
        Assert.Equal(VertexStatus.Unvisited, state.VertexStatuses["A"]);
        Assert.Equal(VertexStatus.Unvisited, state.VertexStatuses["B"]);
        Assert.Empty(state.VertexNotes);
        Assert.Null(state.HighlightedEdge);
        Assert.Equal(string.Empty, state.StructureName);
        Assert.Empty(state.StructureContents);
        Assert.Throws<ArgumentNullException>(
            () => new RunState(null!)
        );
        Assert.Throws<ArgumentException>(
            () => new RunState(new[] { "A", "A" })
        );
        Assert.Throws<ArgumentException>(
            () => new RunState(new[] { " " })
        );

    }

    [Fact]
    public void Mutators_UpdateAndClearValuesCorrectly()
    {
        // Given
        var state = new RunState(new[] { "A", "B" });
        // When
        state.SetVertexStatus("A", VertexStatus.Visiting);
        state.SetVertexNote("A", "P1");
        state.SetHighlightedEdge(("A", "B"));
        state.SetStructureName("Backlog");
        // Then
        Assert.Equal(VertexStatus.Visiting, state.VertexStatuses["A"]);
        Assert.Equal("P1", state.VertexNotes["A"]);
        Assert.Equal(("A", "B"), state.HighlightedEdge);
        Assert.Equal("Backlog", state.StructureName);

        // When
        state.SetVertexNote("A", null);
        state.SetHighlightedEdge(null);
        state.SetStructureName(string.Empty);
        // Then
        Assert.False(state.VertexNotes.ContainsKey("A"));
        Assert.Null(state.HighlightedEdge);
        Assert.Equal(string.Empty, state.StructureName);

        Assert.Throws<ArgumentException>(
            () => state.SetVertexStatus("A9", VertexStatus.Finished)
        );
        Assert.Throws<ArgumentException>(
            () => state.SetHighlightedEdge(("A", "A9"))
        );
        Assert.Throws<ArgumentNullException>(
            () => state.SetStructureName(null!)
        );
        Assert.Throws<ArgumentNullException>(
            () => state.SetVertexStatus(null!, VertexStatus.Finished)
        );
        Assert.Throws<ArgumentNullException>(
            () => state.SetVertexNote(null!, "x")
        );
        Assert.Throws<ArgumentException>(
            () => state.SetVertexNote("A9", "x")
        );
        Assert.Throws<ArgumentException>(
            () => state.SetHighlightedEdge(("A9", "B"))
        );
    }
    [Fact]
    public void StructureContents_InsertRemoveAndValidateBounds()
    {
        // Given
        var state = new RunState(new[] { "A1" });
        // When
        state.InsertItem(0, "A1");
        state.InsertItem(1, "A2");
        state.InsertItem(1, "A1.5");
        Assert.Equal(new[] { "A1", "A1.5", "A2" }, state.StructureContents);

        state.RemoveItemAt(1);
        Assert.Equal(new[] { "A1", "A2" }, state.StructureContents);
        // Then
        Assert.Throws<ArgumentNullException>(
            () => state.InsertItem(0, null!)
        );
        Assert.Throws<ArgumentOutOfRangeException>(
            () => state.InsertItem(-1, "X")
        );
        Assert.Throws<ArgumentOutOfRangeException>(
            () => state.InsertItem(3, "X")
        );
        Assert.Throws<ArgumentOutOfRangeException>(
            () => state.RemoveItemAt(-1)
        );
        Assert.Throws<ArgumentOutOfRangeException>(
            () => state.RemoveItemAt(2)
        );
    }
    [Fact]
    public void RemoveItemAt_WhenEmpty_ThrowsArgumentOutOfRangeException()
    {
        // Given
        var state = new RunState(new[] { "A" });
        // When
        // Then
        Assert.Throws<ArgumentOutOfRangeException>(
            () => state.RemoveItemAt(0)
        );
    }
}
