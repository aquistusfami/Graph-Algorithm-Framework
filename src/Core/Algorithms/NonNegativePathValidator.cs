using GraphAlgorithmFramework.Core.Graphs;
using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Core.Algorithms;

internal static class NonNegativePathValidator
{
    public static void ValidateInput(IReadOnlyGraph graph, RunParameters parameters)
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
}
