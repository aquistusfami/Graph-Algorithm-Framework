using GraphAlgorithmFramework.Core.Graphs;
using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Core.Algorithms;

public sealed class DfsAlgorithm : IGraphAlgorithm
{
    private readonly Pseudocode pseudocode;

    public string Name => "DFS";
    public bool RequiresTarget => false;
    public Pseudocode Pseudocode => pseudocode;

    public DfsAlgorithm()
    {
        pseudocode = new Pseudocode(new[]
        {
            "Gọi DFS(s)",
            "DFS(u): Đánh dấu u là Đang xét, ghi thứ tự duyệt, đưa u vào Call Stack",
            "   Với mỗi đỉnh kề v của u:",
            "       Nếu v là Chưa xét:",
            "           Gọi đệ quy DFS(v)",
            "   Đánh dấu u là Đã xong, lấy u ra khỏi Call Stack"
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
        var order = new List<string>();

        recorder.SetStructureName("Ngăn xếp gọi (Call Stack)");
        recorder.CommitStep(0, $"Gọi DFS({parameters.Source}).");

        Explore(parameters.Source);

        return new AlgorithmRunOutcome(recorder.Steps, new TraversalResult(order));

        void Explore(string current)
        {
            order.Add(current);
            recorder.SetHighlightedEdge(null);
            recorder.SetStatus(current, VertexStatus.Visiting);
            recorder.SetNote(current, $"#{order.Count}");
            recorder.Enqueue(current);
            recorder.CommitStep(1, $"DFS({current}): Đánh dấu {current} là Đang xét (#{order.Count}), đưa vào Call Stack.");

            foreach (var (next, _) in GraphAdjacency.GetNeighbors(graph, current))
            {
                var isNew = recorder.GetStatus(next) == VertexStatus.Unvisited;
                recorder.SetHighlightedEdge((current, next));
                recorder.CommitStep(3, isNew
                    ? $"Xét cạnh ({current}, {next}): {next} là Chưa xét."
                    : $"Xét cạnh ({current}, {next}): {next} không phải Chưa xét, bỏ qua.");

                if (isNew)
                {
                    recorder.CommitStep(4, $"Gọi đệ quy DFS({next}).");
                    Explore(next);
                }
            }

            recorder.SetHighlightedEdge(null);
            recorder.SetStatus(current, VertexStatus.Finished);
            recorder.RemoveAt(recorder.StructureCount - 1);
            recorder.CommitStep(5, $"Đánh dấu {current} là Đã xong, lấy {current} ra khỏi Call Stack.");
        }
    }
}
