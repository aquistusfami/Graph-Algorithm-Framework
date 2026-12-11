using GraphAlgorithmFramework.Core.Graphs;
using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Core.Algorithms;

public sealed class BfsAlgorithm : IGraphAlgorithm
{
    private readonly Pseudocode pseudocode;

    public string Name => "BFS";
    public bool RequiresTarget => false;
    public Pseudocode Pseudocode => pseudocode;

    public BfsAlgorithm()
    {
        pseudocode = new Pseudocode(new[]
        {
            "Khởi tạo hàng đợi Q rỗng; đánh dấu s là Đang chờ, đưa s vào Q",
            "Lặp khi Q khác rỗng:",
            "    Lấy đỉnh u ở đầu Q, đánh dấu Đang xét và ghi vào thứ tự duyệt",
            "    Với mỗi đỉnh kề v của u:",
            "        Nếu v là Chưa xét:",
            "            Đánh dấu v là Đang chờ, đưa v vào cuối Q",
            "    Đánh dấu u là Đã xong"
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
            throw new RunRuleException($"Không tìm thấy đỉnh '{parameters.Source}'.");
        }
    }

    public AlgorithmRunOutcome Run(IReadOnlyGraph graph, RunParameters parameters)
    {
        ValidateInput(graph, parameters);

        var recorder = new StepRecorder(graph.Vertices.Select(v => v.Label));
        var queue = new Queue<string>();
        var order = new List<string>();

        // Dòng 0: khởi tạo
        recorder.SetStructureName("Hàng đợi (Queue)");
        recorder.SetStatus(parameters.Source, VertexStatus.Queued);
        recorder.Enqueue(parameters.Source);
        queue.Enqueue(parameters.Source);
        recorder.CommitStep(0, $"Khởi tạo hàng đợi với {parameters.Source}.");

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            order.Add(current);

            // Dòng 2: lấy ở đầu hàng đợi
            recorder.SetHighlightedEdge(null);
            recorder.RemoveAt(0);
            recorder.SetStatus(current, VertexStatus.Visiting);
            recorder.SetNote(current, $"#{order.Count}");
            recorder.CommitStep(2, $"Lấy đỉnh {current} ở đầu Q, đánh dấu Đang xét (#{order.Count}).");

            foreach (var (next, _) in GraphAdjacency.GetNeighbors(graph, current))
            {
                var isNew = recorder.GetStatus(next) == VertexStatus.Unvisited;

                // Dòng 4: tô cạnh & kiểm tra
                recorder.SetHighlightedEdge((current, next));
                recorder.CommitStep(4, isNew
                    ? $"Xét cạnh ({current}, {next}): {next} là chưa xét."
                    : $"Xét cạnh ({current}, {next}): {next} đã xét hoặc đang chờ, bỏ qua.");

                if (isNew)
                {
                    // Dòng 5: đánh dấu chờ & đưa vào cuối hàng đợi
                    recorder.SetStatus(next, VertexStatus.Queued);
                    recorder.Enqueue(next);
                    queue.Enqueue(next);
                    recorder.CommitStep(5, $"Đánh dấu {next} là Đang chờ và đưa vào cuối Q.");
                }
            }

            // Dòng 6: hoàn tất current
            recorder.SetHighlightedEdge(null);
            recorder.SetStatus(current, VertexStatus.Finished);
            recorder.CommitStep(6, $"Đánh dấu {current} là Đã xong.");
        }

        return new AlgorithmRunOutcome(recorder.Steps, new TraversalResult(order));
    }
}
