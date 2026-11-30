namespace GraphAlgorithmFramework.Core.Graphs;

public sealed class Graph : IReadOnlyGraph
{
    private readonly List<Vertex> vertices = new();
    private readonly List<Edge> edges = new();

    public string Name { get; }
    public bool IsDirected { get; }
    public bool IsWeighted { get; }
    public IReadOnlyList<Vertex> Vertices { get; }
    public IReadOnlyList<Edge> Edges { get; }

    public Graph(string name, bool isDirected, bool isWeighted)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new GraphRuleException("Tên đồ thị không được để trống");
        }

        Name = name;
        IsDirected = isDirected;
        IsWeighted = isWeighted;
        Vertices = vertices.AsReadOnly();
        Edges = edges.AsReadOnly();
    }

    public bool IsEmpty() => vertices.Count == 0;

    public string AddVertex(double x, double y)
    {
        var label = GenerateVertexLabel();
        AddVertex(label, x, y);
        return label;
    }

    public void AddVertex(string label, double x, double y)
    {
        var normalizedLabel = NormalizeLabel(label);
        if (vertices.Exists(vertex => vertex.Label == normalizedLabel))
        {
            throw new GraphRuleException($"Nhãn đỉnh '{normalizedLabel}' đã tồn tại");
        }

        vertices.Add(new Vertex(normalizedLabel, x, y));
    }

    public void RemoveVertex(string label)
    {
        var vertex = GetRequiredVertex(label);
        edges.RemoveAll(edge => edge.From == vertex || edge.To == vertex);
        vertices.Remove(vertex);
    }

    public void MoveVertex(string label, double x, double y)
    {
        var vertex = GetRequiredVertex(label);
        vertex.MoveTo(x, y);
    }

    public void AddEdge(string from, string to, double weight)
    {
        var source = GetRequiredVertex(from);
        var target = GetRequiredVertex(to);

        if (source == target)
        {
            throw new GraphRuleException("Không được thêm cạnh khuyên");
        }

        if (FindEdge(source, target) is not null)
        {
            throw new GraphRuleException($"Cạnh giữa '{from}' và '{to}' đã tồn tại");
        }

        var effectiveWeight = IsWeighted ? weight : 1;
        edges.Add(new Edge(source, target, effectiveWeight));
    }

    public void RemoveEdge(string from, string to)
    {
        var source = GetRequiredVertex(from);
        var target = GetRequiredVertex(to);
        var edge = FindEdge(source, target)
            ?? throw new GraphRuleException($"Không tìm thấy cạnh giữa '{from}' và '{to}'.");
        edges.Remove(edge);
    }

    public void SetEdgeWeight(string from, string to, double weight)
    {
        if (!IsWeighted)
        {
            throw new GraphRuleException("Không thể đổi trọng số của đồ thị không có trọng số");
        }

        var source = GetRequiredVertex(from);
        var target = GetRequiredVertex(to);
        var edge = FindEdge(source, target)
            ?? throw new GraphRuleException($"Không tìm thấy cạnh giữa '{from}' và '{to}'.");
        edge.SetWeight(weight);
    }

    private Vertex GetRequiredVertex(string label)
    {
        var normalizedLabel = NormalizeLabel(label);
        return vertices.Find(vertex => vertex.Label == normalizedLabel)
            ?? throw new GraphRuleException($"Không tìm thấy đỉnh '{normalizedLabel}'.");
    }


    private Edge? FindEdge(Vertex from, Vertex to) =>
        edges.Find(edge => IsDirected
            ? edge.From == from && edge.To == to
            : (edge.From == from && edge.To == to) || (edge.From == to && edge.To == from));

    private string GenerateVertexLabel()
    {
        var index = 1;
        while (vertices.Exists(vertex => vertex.Label == $"V{index}"))
        {
            index++;
        }

        return $"V{index}";
    }

    private static string NormalizeLabel(string label)
    {
        if (string.IsNullOrWhiteSpace(label))
        {
            throw new GraphRuleException("Nhãn đỉnh không được để trống");
        }

        return label.Trim();
    }
}
