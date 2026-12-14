using System.Globalization;
using GraphAlgorithmFramework.Core.Graphs;
using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Core.Algorithms;

public sealed class AStarAlgorithm : IGraphAlgorithm
{
    private readonly Pseudocode pseudocode;

    public string Name => "A*";
    public bool RequiresTarget => true;
    public Pseudocode Pseudocode => pseudocode;

    public AStarAlgorithm()
    {
        pseudocode = new Pseudocode(new[]
        {
            "Tính k và h, đặt g[v] = inf với mọi v, g[s] = 0, đưa (s, h[s]) vào PQ",
            "Lặp khi PQ khác rỗng:",
            "   Lấy đỉnh u có f[u] nhỏ nhất khỏi PQ",
            "   Nếu u đã ở trạng thái Đã xong thì bỏ qua",
            "   Đánh dấu u là Đang xét, nếu u là đích thì dừng tìm kiếm",
            "   Với mỗi cạnh (u, v) có trọng số w:",
            "       Nếu g[u] + w < g[v], cập nhật g[v], prev[v] = u và đưa (v, g[v] + h[v]) vào PQ",
            "   Đánh dấu u là Đã xong",
            "Truy vết từ đích về nguồn qua prev[] và tô đường đi ngắn nhất (nếu tìm thấy)"
        });
    }

    public void ValidateInput(IReadOnlyGraph graph, RunParameters parameters)
    {
        NonNegativePathValidator.ValidateInput(graph, parameters);
    }

    private static double Distance(Vertex a, Vertex b)
    {
        var dx = a.X - b.X;
        var dy = a.Y - b.Y;
        return double.Hypot(dx, dy);
    }
    public AlgorithmRunOutcome Run(IReadOnlyGraph graph, RunParameters parameters)
    {
        ValidateInput(graph, parameters);

        var k = double.PositiveInfinity;
        foreach (var edge in graph.Edges)
        {
            var distance = Distance(edge.From, edge.To);
            if (distance == 0)
            {
                continue;
            }
            k = Math.Min(k, edge.Weight / distance);
        }
        if (k == double.PositiveInfinity)
        {
            k = 0;
        }

        var source = parameters.Source;
        var target = parameters.Target!;
        var targetVertex = graph.Vertices.First(v => v.Label == target);
        var h = new Dictionary<string, double>();

        foreach (var vertex in graph.Vertices)
        {
            h[vertex.Label] = k * Distance(vertex, targetVertex);
        }

        var recorder = new StepRecorder(graph.Vertices.Select(v => v.Label));
        var g = new Dictionary<string, double>();
        var prev = new Dictionary<string, string>();
        var pq = new List<(string Label, double G, double F)>();

        recorder.SetStructureName("Hàng đợi ưu tiên (PQ)");
        foreach (var vertex in graph.Vertices)
        {
            g[vertex.Label] = double.PositiveInfinity;
            recorder.SetNote(vertex.Label, "g = inf");
        }

        g[source] = 0;
        recorder.SetNote(source, $"g = 0, f = {Format(h[source])}");
        recorder.SetStatus(source, VertexStatus.Queued);
        InsertIntoPq(source, 0);
        if (k == 0)
        {
            recorder.CommitStep(0, $"A* hoạt động như Dijkstra do k = {Format(k)}");
        }
        else
        {
            recorder.CommitStep(0, $"Tính được k = {Format(k)}, g[{source}] = 0, f[{source}] = {Format(h[source])}");
        }

        while (pq.Count > 0)
        {
            var (u, gU, fU) = pq[0];
            pq.RemoveAt(0);
            recorder.RemoveAt(0);
            recorder.SetHighlightedEdge(null);
            recorder.CommitStep(2, $"Lấy {u} (f = {Format(fU)}) nhỏ nhất khỏi PQ.");

            if (recorder.GetStatus(u) == VertexStatus.Finished)
            {
                recorder.CommitStep(3, $"{u} đã ở trạng thái Đã xong, bỏ qua.");
                continue;
            }

            recorder.SetStatus(u, VertexStatus.Visiting);
            if (u == target)
            {
                recorder.CommitStep(4, $"Đánh dấu {u} là Đang xét, {u} là đích nên dừng tìm kiếm.");
                break;
            }
            recorder.CommitStep(4, $"Đánh dấu {u} là Đang xét.");

            foreach (var (v, w) in GraphAdjacency.GetNeighbors(graph, u))
            {
                var candidate = g[u] + w;
                recorder.SetHighlightedEdge((u, v));
                if (candidate < g[v])
                {
                    g[v] = candidate;
                    prev[v] = u;
                    var f = candidate + h[v];
                    recorder.SetNote(v, $"g = {Format(candidate)}, f = {Format(f)}");
                    if (recorder.GetStatus(v) == VertexStatus.Unvisited)
                    {
                        recorder.SetStatus(v, VertexStatus.Queued);
                    }
                    InsertIntoPq(v, candidate);
                    recorder.CommitStep(6, $"Xét cạnh ({u}, {v}) trọng số {Format(w)}: cập nhật g[{v}] = {Format(candidate)}, f[{v}] = {Format(f)}, prev[{v}] = {u}, đưa vào PQ.");
                }
                else
                {
                    recorder.CommitStep(6, $"Xét cạnh ({u}, {v}) trọng số {Format(w)}: không cải thiện g[{v}] ({Format(g[v])}), bỏ qua.");
                }
            }

            recorder.SetHighlightedEdge(null);
            recorder.SetStatus(u, VertexStatus.Finished);
            recorder.CommitStep(7, $"Đánh dấu {u} là Đã xong.");
        }

        recorder.SetHighlightedEdge(null);
        if (double.IsFinite(g[target]))
        {
            var path = new List<string>();
            for (var cur = target; ; cur = prev[cur])
            {
                path.Add(cur);
                if (cur == source) break;
            }
            path.Reverse();

            foreach (var stop in path)
            {
                recorder.SetStatus(stop, VertexStatus.OnPath);
            }
            recorder.CommitStep(8, $"Đường đi ngắn nhất: {string.Join(" -> ", path)} (tổng trọng số: {Format(g[target])}).");
            return new AlgorithmRunOutcome(recorder.Steps, new PathResult(path, g[target], true));
        }
        recorder.CommitStep(8, $"Không tìm thấy đường đi từ {source} đến {target}.");
        return new AlgorithmRunOutcome(recorder.Steps, new PathResult(Array.Empty<string>(), 0, found: false));

        void InsertIntoPq(string label, double cost)
        {
            var f = cost + h[label];
            var idx = 0;
            while (idx < pq.Count &&
                (
                pq[idx].F < f ||
                    (
                    pq[idx].F == f && StringComparer.Ordinal.Compare(pq[idx].Label, label) <= 0
                    )
                )
            )
            {
                idx++;
            }
            pq.Insert(idx, (label, cost, f));
            recorder.InsertAt(idx, $"{label} (g={Format(cost)}, h={Format(h[label])}, f={Format(f)})");
        }
    }

    private static string Format(double value) =>
        double.IsPositiveInfinity(value) ? "inf" : value.ToString("0.##", CultureInfo.InvariantCulture);
}
