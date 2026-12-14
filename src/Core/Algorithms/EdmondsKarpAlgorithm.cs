using System.Globalization;
using GraphAlgorithmFramework.Core.Graphs;
using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Core.Algorithms;

public sealed class EdmondsKarpAlgorithm : IGraphAlgorithm
{
    private readonly Pseudocode pseudocode;

    public string Name => "Edmonds-Karp (Ford-Fulkerson dùng BFS)";
    public bool RequiresTarget => true;
    public Pseudocode Pseudocode => pseudocode;

    public EdmondsKarpAlgorithm()
    {
        pseudocode = new Pseudocode(new[]
        {
            "Lần đầu đặt f = 0, F = 0. Mỗi vòng xóa bảng cha, đặt Q = [s] và tập đã thăm = {s}",
            "Lặp khi Q khác rỗng và chưa gặp t:",
            "   Lấy u ở đầu Q. Với mỗi v kề dư chưa thăm, đánh dấu v, ghi cha u, thêm v vào Q và dừng nếu v = t",
            "Nếu chưa gặp t, trả F và lát cắt với S là tập đỉnh đã thăm",
            "Truy vết từ t về s để dựng đường P, đặt Δ = min r(u,v) trên P",
            "Rút ngược rồi đẩy thuận trên P với lượng Δ, tăng F thêm Δ và quay lại dòng đầu"
        });
    }

    public void ValidateInput(IReadOnlyGraph graph, RunParameters parameters)
    {
        NonNegativePathValidator.ValidateInput(graph, parameters);
        if (!graph.IsDirected)
        {
            throw new RunRuleException("Thuật toán yêu cầu đồ thị có hướng.");
        }
        if (!graph.IsWeighted)
        {
            throw new RunRuleException("Thuật toán yêu cầu đồ thị có trọng số.");
        }
        if (parameters.Source == parameters.Target)
        {
            throw new RunRuleException("Thuật toán yêu cầu đỉnh nguồn khác đỉnh đích.");
        }
    }

    public AlgorithmRunOutcome Run(IReadOnlyGraph graph, RunParameters parameters)
    {
        ValidateInput(graph, parameters);

        var source = parameters.Source;
        var target = parameters.Target!;
        var recorder = new StepRecorder(graph.Vertices.Select(v => v.Label));
        var capacity = new Dictionary<(string From, string To), double>();
        var flow = new Dictionary<(string From, string To), double>();
        double maxFlow = 0;

        foreach (var edge in graph.Edges)
        {
            var key = (edge.From.Label, edge.To.Label);
            capacity[key] = edge.Weight;
            flow[key] = 0;
            var note = $"0/{Format(edge.Weight)}";
            recorder.SetEdgeNote(key, note);
        }

        double Residual(string u, string v)
        {
            var c = capacity.GetValueOrDefault((u, v));
            var fuv = flow.GetValueOrDefault((u, v));
            var fvu = flow.GetValueOrDefault((v, u));
            return c - fuv + fvu;
        }

        IEnumerable<string> GetResidualNeighbors(string u)
        {
            return graph.Vertices.Select(v => v.Label)
            .Where(v => Residual(u, v) > 1e-9)
            .OrderBy(v => v, StringComparer.Ordinal);
        }

        while (true)
        {
            var queue = new Queue<string>();
            var visited = new HashSet<string>();
            var parent = new Dictionary<string, string>();

            queue.Enqueue(source);
            visited.Add(source);

            recorder.SetHighlightedEdge(null);
            foreach (var v in graph.Vertices)
            {
                recorder.SetStatus(v.Label, VertexStatus.Unvisited);
            }

            while (recorder.StructureCount > 0)
            {
                recorder.RemoveAt(recorder.StructureCount - 1);
            }

            recorder.SetStructureName("Hàng đợi (Queue)");
            recorder.SetStatus(source, VertexStatus.Queued);
            recorder.Enqueue(source);
            recorder.CommitStep(0, $"Khởi tạo BFS từ đỉnh nguồn {source}, đặt Q = [{source}] và tập đã thăm = {{{source}}}.");

            string? previous = null;
            while (queue.Count != 0 && !visited.Contains(target))
            {
                if (previous is not null)
                {
                    recorder.SetStatus(previous, VertexStatus.Finished);
                }

                var u = queue.Dequeue();
                recorder.RemoveAt(0);
                recorder.SetStatus(u, VertexStatus.Visiting);
                previous = u;

                foreach (var v in GetResidualNeighbors(u))
                {
                    if (visited.Contains(v))
                    {
                        continue;
                    }

                    visited.Add(v);
                    parent[v] = u;
                    queue.Enqueue(v);
                    recorder.SetStatus(v, VertexStatus.Queued);
                    recorder.Enqueue(v);

                    if (v == target)
                    {
                        break;
                    }
                }

                recorder.CommitStep(2, $"Lấy {u} khỏi hàng đợi và mở rộng các đỉnh kề trong mạng dư chưa thăm.");
            }

            if (!visited.Contains(target))
            {
                if (previous is not null)
                {
                    recorder.SetStatus(previous, VertexStatus.Finished);
                }

                var sourceSide = visited.OrderBy(v => v, StringComparer.Ordinal).ToList();

                var cutEdges = graph.Edges
                    .Where(edge => visited.Contains(edge.From.Label) && !visited.Contains(edge.To.Label))
                    .Select(edge => (edge.From.Label, edge.To.Label, edge.Weight))
                    .ToList();

                recorder.CommitStep(3, $"Không còn đường tăng luồng từ {source} đến {target}. Luồng cực đại F = {Format(maxFlow)}.");
                var flowResult = new FlowResult(maxFlow, sourceSide, cutEdges);

                return new AlgorithmRunOutcome(recorder.Steps, flowResult);
            }

            var path = new List<string>();
            var current = target;
            var delta = double.PositiveInfinity;

            while (current != source)
            {
                path.Add(current);
                var prev = parent[current];
                delta = Math.Min(delta, Residual(prev, current));
                current = prev;
            }

            path.Add(source);
            path.Reverse();

            while (recorder.StructureCount > 0)
            {
                recorder.RemoveAt(recorder.StructureCount - 1);
            }
            recorder.SetStructureName("Đường tăng luồng");
            foreach (var vertex in path)
            {
                recorder.SetStatus(vertex, VertexStatus.OnPath);
                recorder.Enqueue(vertex);
            }

            var pathDisplay = string.Join(" -> ", path);
            var deltaDisplay = Format(delta);
            recorder.CommitStep(4, $"Tìm được đường tăng luồng {pathDisplay} với Δ = {deltaDisplay}.");
            var changes = new List<string>();
            for (int i = 0; i < path.Count - 1; i++)
            {
                var u = path[i];
                var v = path[i + 1];

                var reverseFlow = flow.GetValueOrDefault((v, u));
                var cancel = Math.Min(delta, reverseFlow);
                var push = delta - cancel;

                if (cancel > 1e-9)
                {
                    flow[(v, u)] = reverseFlow - cancel;
                    recorder.SetEdgeNote((v, u), $"{Format(flow[(v, u)])}/{Format(capacity[(v, u)])}");
                    changes.Add($"Rút luồng {v} -> {u}: {Format(reverseFlow)} -> {Format(flow[(v, u)])}");
                }

                if (push > 1e-9)
                {
                    var oldFwd = flow.GetValueOrDefault((u, v));
                    flow[(u, v)] = oldFwd + push;
                    recorder.SetEdgeNote((u, v), $"{Format(flow[(u, v)])}/{Format(capacity[(u, v)])}");
                    changes.Add($"Đẩy luồng {u} -> {v}: {Format(oldFwd)} -> {Format(flow[(u, v)])}");
                }
            }

            maxFlow += delta;
            recorder.CommitStep(5, $"{string.Join("\n", changes)}\nTăng thêm Δ = {Format(delta)}. Tổng luồng hiện tại F = {Format(maxFlow)}.");
        }


    }
    private static string Format(double value) =>
        double.IsPositiveInfinity(value) ? "inf" : value.ToString("0.##", CultureInfo.InvariantCulture);
}
