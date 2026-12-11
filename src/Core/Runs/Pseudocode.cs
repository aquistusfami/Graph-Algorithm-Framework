namespace GraphAlgorithmFramework.Core.Runs;

public sealed class Pseudocode
{
    private readonly List<string> lines;
    public IReadOnlyList<string> Lines { get; }
    public Pseudocode(IEnumerable<string> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var copy = new List<string>();
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                throw new RunRuleException("Dòng mã giả không được để trống.");
            }
            copy.Add(line);
        }

        if (copy.Count == 0)
        {
            throw new RunRuleException("Mã giả phải có ít nhất một dòng.");
        }

        this.lines = copy;
        Lines = this.lines.AsReadOnly();
    }

    public bool IsValidLine(int index) => index >= 0 && index < lines.Count;
    public string GetLine(int index)
    {
        if (!IsValidLine(index))
        {
            throw new RunRuleException($"Chỉ số dòng {index} không hợp lệ.");
        }

        return lines[index];
    }
}
