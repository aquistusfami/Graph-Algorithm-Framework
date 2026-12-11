using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Tests.Core;

public sealed class PseudocodeTests
{
    [Fact]
    public void Constructor_CopiesInputAndRejectInvalid()
    {
        // Given
        var source = new List<string> { "Đun nước", "Cho mì vào" };
        var pseudocode = new Pseudocode(source);
        // When
        source[0] = "Injection";
        // Then
        Assert.Equal("Đun nước", pseudocode.GetLine(0));
        Assert.Equal(2, pseudocode.Lines.Count);
        Assert.Throws<ArgumentNullException>(
            () => new Pseudocode(null!)
        );
        Assert.Throws<RunRuleException>(
            () => new Pseudocode(Array.Empty<string>())
        );
        Assert.Throws<RunRuleException>(
            () => new Pseudocode(new[] { "Hợp lệ", "   " })
        );
    }

    [Fact]
    public void IndexChecks_ValidateZeroBasedBounds()
    {
        // Given
        var pseudocode = new Pseudocode(new[] { "Line 0", "Line 1" });
        // When

        // Then
        Assert.True(pseudocode.IsValidLine(0));
        Assert.True(pseudocode.IsValidLine(1));
        Assert.False(pseudocode.IsValidLine(-1));
        Assert.False(pseudocode.IsValidLine(2));
        Assert.Throws<RunRuleException>(
            () => pseudocode.GetLine(-1)
        );
        Assert.Throws<RunRuleException>(
            () => pseudocode.GetLine(2)
        );
    }
}
