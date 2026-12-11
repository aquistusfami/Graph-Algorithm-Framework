using GraphAlgorithmFramework.Core.Graphs;

namespace GraphAlgorithmFramework.Core.Runs;

public interface IGraphAlgorithm
{
    string Name { get; }
    bool RequiresTarget { get; }
    Pseudocode Pseudocode { get; }

    void ValidateInput(IReadOnlyGraph graph, RunParameters parameters);
    AlgorithmRunOutcome Run(IReadOnlyGraph graph, RunParameters parameters);
}
