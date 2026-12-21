using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Tests.Core;

public sealed class EdgeNoteChangeTests
{
    [Fact]
    public void EdgeNoteChange_ApplyAndUndo_HandlesNullAndValue()
    {
        // Given
        var state = new RunState(new[] { "A", "B" });
        var add = new EdgeNoteChange(("A", "B"), null, "#1");
        var update = new EdgeNoteChange(("A", "B"), "#1", "#2");
        // When
        add.Apply(state);
        // Then
        Assert.Equal("#1", state.EdgeNotes[("A", "B")]);
        // When
        update.Apply(state);
        // Then
        Assert.Equal("#2", state.EdgeNotes[("A", "B")]);

        // When
        update.Undo(state);
        // Then
        Assert.Equal("#1", state.EdgeNotes[("A", "B")]);

        // When
        add.Undo(state);
        // Then
        Assert.False(state.EdgeNotes.ContainsKey(("A", "B")));

        // Then
        Assert.Throws<ArgumentNullException>(
            () => new EdgeNoteChange((null!, "B"), "A", "B")
        );
        Assert.Throws<ArgumentNullException>(
            () => new EdgeNoteChange(("A", null!), "A", "B")
        );
        Assert.Throws<ArgumentException>(
            () => new EdgeNoteChange(("  ", "A"), "A", "B")
        );
        Assert.Throws<ArgumentException>(
            () => new EdgeNoteChange(("B", "  "), "A", "B")
        );
        Assert.Throws<ArgumentNullException>(
            () => add.Apply(null!)
        );
        Assert.Throws<ArgumentNullException>(
            () => add.Undo(null!)
        );
    }
}
