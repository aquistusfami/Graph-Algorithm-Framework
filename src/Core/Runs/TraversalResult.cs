namespace GraphAlgorithmFramework.Core.Runs;

public sealed class TraversalResult : RunResult
{
    private readonly List<string> visitOrder;
    public IReadOnlyList<string> VisitOrder { get; }

    public TraversalResult(IEnumerable<string> visitOrder)
    {
        ArgumentNullException.ThrowIfNull(visitOrder);
        var copy = new List<string>();
        foreach (var item in visitOrder)
        {
            if (string.IsNullOrWhiteSpace(item))
            {
                throw new ArgumentException("Danh sách thăm không được chứa nhãn trống", nameof(visitOrder));
            }
            copy.Add(item);
        }

        this.visitOrder = copy;
        VisitOrder = this.visitOrder.AsReadOnly();
    }

    public override string GetSummary() =>
        visitOrder.Count == 0
            ? "Không có đỉnh nào được duyệt"
            : $"Thứ tự: {string.Join(" -> ", visitOrder)}";
}
