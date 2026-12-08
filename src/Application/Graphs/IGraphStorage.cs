using GraphAlgorithmFramework.Core.Graphs;

namespace GraphAlgorithmFramework.Application.Graphs;

public interface IGraphStorage
{
    void Save(IReadOnlyGraph graph, string fileName);
    Graph Load(string fileName);
    bool Exists(string fileName);
    IReadOnlyList<string> ListFiles();
}
