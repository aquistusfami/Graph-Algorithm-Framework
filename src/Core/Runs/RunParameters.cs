namespace GraphAlgorithmFramework.Core.Runs;

public sealed class RunParameters
{
    private readonly string source;
    private readonly string? target;

    public string Source => source;
    public string? Target => target;

    public RunParameters(string source, string? target)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (string.IsNullOrWhiteSpace(source))
        {
            throw new RunRuleException("Đỉnh nguồn không được để trống.");
        }
        this.source = source.Trim();
        this.target = string.IsNullOrWhiteSpace(target) ? null : target.Trim();
    }
}
