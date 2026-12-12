using System.Globalization;
using GraphAlgorithmFramework.Core.Graphs;
using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Core.Algorithms;

public sealed class DijkstraAlgorithm : IGraphAlgorithm
{
    private readonly Pseudocode pseudocode;

    public string Name => "Dijkstra";
    public bool RequiresTarget => true;
    public Pseudocode Pseudocode => pseudocode;

    public DijkstraAlgorithm()
    {
        pseudocode = new Pseudocode(new[]
        {
            "Khởi tạo d[v] = inf với mọi v; d[s] = 0; đưa (s, 0) vào PQ",
            "Lặp khi PQ khác rỗng:",
            "   Lấy đỉnh u có d[u] nhỏ nhất khỏi PQ",
            "   Nếu u đã ở trạng thái Đã xong thì bỏ qua",
            "   Đánh dấu u là Đang xét; nếu u là đích thì dừng tìm kiếm",
            "   Với mỗi cạnh (u, v) có trọng số w:",
            "       Nếu d[u] + w < d[v]: cập nhật d[v], prev[v] = u, đưa (v, d[v]) vào PQ",
            "   Đánh dấu u là Đã xong",
            "Truy vết từ đích về nguồn qua prev[] và tô đường đi ngắn nhất (nếu tìm thấy)"
        });
    }

    public void ValidateInput(IReadOnlyGraph graph, RunParameters parameters)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(parameters);

        if (graph.IsEmpty())
        {
            throw new RunRuleException("Đồ thị rỗng.");
        }

        if (!graph.Vertices.Any(v => v.Label == parameters.Source))
        {
            throw new RunRuleException($"Không tìm thấy đỉnh xuất phát '{parameters.Source}'.");
        }

        if (string.IsNullOrWhiteSpace(parameters.Target))
        {
            throw new RunRuleException("Thuật toán yêu cầu đỉnh đích.");
        }

        if (!graph.Vertices.Any(v => v.Label == parameters.Target))
        {
            throw new RunRuleException($"Không tìm thấy đỉnh đích '{parameters.Target}'.");
        }

        if (graph.Edges.Any(e => e.Weight < 0))
        {
            throw new RunRuleException("Không hỗ trợ cạnh có trọng số âm.");
        }
    }

    public AlgorithmRunOutcome Run(IReadOnlyGraph graph, RunParameters parameters)
    {
        ValidateInput(graph, parameters);

        var source = parameters.Source;
        var target = parameters.Target!;
        var recorder = new StepRecorder(graph.Vertices.Select(v => v.Label));
        var dist = new Dictionary<string, double>();
        var prev = new Dictionary<string, string>();
        var pq = new List<(string Label, double Weight)>();

        // 0: Khởi tạo
        recorder.SetStructureName("Hàng đợi ưu tiên (PQ)");
        foreach (var vertex in graph.Vertices)
        {
            dist[vertex.Label] = double.PositiveInfinity;
            recorder.SetNote(vertex.Label, "d = inf");
        }
        dist[source] = 0;
        recorder.SetNote(source, "d = 0");
        recorder.SetStatus(source, VertexStatus.Queued);
        InsertIntoPq(source, 0);
        recorder.CommitStep(0, $"Khởi tạo d[v] = inf, d[{source}] = 0, đưa ({source}, 0) vào PQ.");

        while (pq.Count > 0)
        {
            var (u, distU) = pq[0];
            pq.RemoveAt(0);
            recorder.RemoveAt(0);
            recorder.SetHighlightedEdge(null);
            recorder.CommitStep(2, $"Lấy {u} (d = {Format(distU)}) nhỏ nhất khỏi PQ.");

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
                var candidate = dist[u] + w;
                recorder.SetHighlightedEdge((u, v));
                if (candidate < dist[v])
                {
                    dist[v] = candidate;
                    prev[v] = u;
                    recorder.SetNote(v, $"d = {Format(candidate)}");
                    if (recorder.GetStatus(v) == VertexStatus.Unvisited)
                    {
                        recorder.SetStatus(v, VertexStatus.Queued);
                    }
                    InsertIntoPq(v, candidate);
                    recorder.CommitStep(6, $"Xét cạnh ({u}, {v}) trọng số {Format(w)}: cập nhật d[{v}] = {Format(candidate)}, prev[{v}] = {u}, đưa vào PQ.");
                }
                else
                {
                    recorder.CommitStep(6, $"Xét cạnh ({u}, {v}) trọng số {Format(w)}: không cải thiện d[{v}] ({Format(dist[v])}), bỏ qua.");
                }
            }

            recorder.SetHighlightedEdge(null);
            recorder.SetStatus(u, VertexStatus.Finished);
            recorder.CommitStep(7, $"Đánh dấu {u} là Đã xong.");
        }

        recorder.SetHighlightedEdge(null);
        if (double.IsFinite(dist[target]))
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
            recorder.CommitStep(8, $"Đường đi ngắn nhất: {string.Join(" -> ", path)} (tổng trọng số: {Format(dist[target])}).");
            return new AlgorithmRunOutcome(recorder.Steps, new PathResult(path, dist[target], true));
        }
        recorder.CommitStep(8, $"Không tìm thấy đường đi từ {source} đến {target}.");
        return new AlgorithmRunOutcome(recorder.Steps, new PathResult(Array.Empty<string>(), 0, found: false));

        void InsertIntoPq(string label, double weight)
        {
            var idx = 0;
            while (idx < pq.Count &&
                (
                pq[idx].Weight < weight ||
                    (
                    pq[idx].Weight == weight && StringComparer.Ordinal.Compare(pq[idx].Label, label) <= 0
                    )
                )
            )
            {
                idx++;
            }
            pq.Insert(idx, (label, weight));
            recorder.InsertAt(idx, $"{label} (d={Format(weight)})");
        }
    }

    private static string Format(double value) =>
        double.IsPositiveInfinity(value) ? "inf" : value.ToString("0.##", CultureInfo.InvariantCulture);
}
