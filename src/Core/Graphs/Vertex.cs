namespace GraphAlgorithmFramework.Core.Graphs;

public sealed class Vertex
{
    public string Label { get; }
    public double X { get; private set; }
    public double Y { get; private set; }

    internal Vertex(string label, double x, double y)
    {
        if (string.IsNullOrWhiteSpace(label))
        {
            throw new GraphRuleException("Nhãn đỉnh không được để trống");
        }

        Label = label.Trim();
        MoveTo(x, y);
    }

    internal void MoveTo(double x, double y)
    {
        if (!double.IsFinite(x) || !double.IsFinite(y))
        {
            throw new GraphRuleException("Tọa độ đỉnh phải là số hữu hạn");
        }

        X = x;
        Y = y;
    }
}
