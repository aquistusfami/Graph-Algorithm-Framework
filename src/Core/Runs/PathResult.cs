using System.Globalization;

namespace GraphAlgorithmFramework.Core.Runs;

public sealed class PathResult : RunResult
{
    private readonly List<string> path;
    private readonly double totalWeight;
    private readonly bool found;

    public IReadOnlyList<string> Path { get; }
    public double TotalWeight => totalWeight;
    public bool Found => found;

    public PathResult(IEnumerable<string> path, double totalWeight, bool found)
    {
        ArgumentNullException.ThrowIfNull(path);
        var copy = new List<string>();
        foreach (var label in path)
        {
            if (string.IsNullOrWhiteSpace(label))
            {
                throw new ArgumentException("Nhãn đỉnh không được để trống.", nameof(path));
            }
            copy.Add(label);
        }

        if (found)
        {
            if (copy.Count == 0)
            {
                throw new ArgumentException("Tìm thấy nhưng danh sách rỗng.", nameof(path));
            }
            if (!double.IsFinite(totalWeight))
            {
                throw new ArgumentOutOfRangeException(nameof(totalWeight));
            }
        }
        else if (copy.Count > 0)
        {
            throw new ArgumentException("Không tìm thấy thì danh sách phải rỗng.", nameof(path));
        }

        this.path = copy;
        Path = this.path.AsReadOnly();
        this.totalWeight = totalWeight;
        this.found = found;
    }

    public override string GetSummary() =>
        !found
            ? "Không tìm thấy đường đi"
            : $"Đường đi ngắn nhất: {string.Join(" -> ", path)} (tổng trọng số: {totalWeight.ToString("0.##", CultureInfo.InvariantCulture)})";
}
