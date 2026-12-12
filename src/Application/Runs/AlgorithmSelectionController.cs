using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Application.Runs;

public sealed class AlgorithmSelectionController
{
    private readonly List<IGraphAlgorithm> algorithms;

    public AlgorithmSelectionController(IEnumerable<IGraphAlgorithm> algorithms)
    {
        ArgumentNullException.ThrowIfNull(algorithms);
        var copy = new List<IGraphAlgorithm>();
        foreach (var algorithm in algorithms)
        {
            if (algorithm is null)
            {
                throw new ArgumentException("Danh sách thuật toán không được chứa null", nameof(algorithms));
            }
            copy.Add(algorithm);
        }

        if (copy.Count == 0)
        {
            throw new ArgumentException("Phải có ít nhất một thuật toán", nameof(algorithms));
        }

        this.algorithms = copy;
    }

    public IReadOnlyList<IGraphAlgorithm> GetAlgorithms() => algorithms.AsReadOnly();

    public RunParameters CreateParameters(string source, string? target) => new RunParameters(source, target);
}
