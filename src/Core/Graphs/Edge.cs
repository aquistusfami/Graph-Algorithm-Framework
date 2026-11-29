namespace GraphAlgorithmFramework.Core.Graphs;

public sealed class Edge
{
    public Vertex From { get; }
    public Vertex To { get; }
    public double Weight { get; private set; }

    internal Edge(Vertex from, Vertex to, double weight)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);

        if (from == to)
        {
            throw new GraphRuleException("Không tạo được cạnh khuyên");
        }

        From = from;
        To = to;
        SetWeight(weight);
    }

    internal void SetWeight(double weight)
    {
        if (!double.IsFinite(weight))
        {
            throw new GraphRuleException("Trọng số cạnh phải là số hữu hạn");
        }

        Weight = weight;
    }
}
