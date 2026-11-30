using GraphAlgorithmFramework.Application.Runs;
using GraphAlgorithmFramework.Core.Graphs;
using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Application.Graphs;

public sealed class GraphEditorController
{
    private Graph currentGraph;
    private bool hasUnsavedChanges;
    private readonly AlgorithmRunController runController;

    public IReadOnlyGraph CurrentGraph => currentGraph;
    public bool HasUnsavedChanges => hasUnsavedChanges;

    public GraphEditorController(AlgorithmRunController runController)
    {
        ArgumentNullException.ThrowIfNull(runController);
        this.runController = runController;
        currentGraph = new Graph("Untitled", isDirected: false, isWeighted: false);
        hasUnsavedChanges = false;
    }

    public void NewGraph(string name, bool isDirected, bool isWeighted)
    {
        EnsureCanEdit();
        currentGraph = new Graph(name, isDirected, isWeighted);
        hasUnsavedChanges = false;
    }

    public void AddVertex(double x, double y)
    {
        EnsureCanEdit();
        currentGraph.AddVertex(x, y);
        hasUnsavedChanges = true;
    }

    public void RemoveVertex(string label)
    {
        EnsureCanEdit();
        currentGraph.RemoveVertex(label);
        hasUnsavedChanges = true;
    }

    public void MoveVertex(string label, double x, double y)
    {
        EnsureCanEdit();
        currentGraph.MoveVertex(label, x, y);
        hasUnsavedChanges = true;
    }

    public void AddEdge(string from, string to, double weight)
    {
        EnsureCanEdit();
        currentGraph.AddEdge(from, to, weight);
        hasUnsavedChanges = true;
    }

    public void RemoveEdge(string from, string to)
    {
        EnsureCanEdit();
        currentGraph.RemoveEdge(from, to);
        hasUnsavedChanges = true;
    }

    public void SetEdgeWeight(string from, string to, double weight)
    {
        EnsureCanEdit();
        currentGraph.SetEdgeWeight(from, to, weight);
        hasUnsavedChanges = true;
    }

    public void ReplaceGraph(Graph graph)
    {
        EnsureCanEdit();
        ArgumentNullException.ThrowIfNull(graph);
        currentGraph = graph;
        hasUnsavedChanges = false;
    }

    public void MarkSaved()
    {
        hasUnsavedChanges = false;
    }

    public void EnsureCanEdit()
    {
        if (runController.HasSession)
        {
            throw new RunRuleException("Không thể chỉnh sửa đồ thị khi đang có phiên chạy.");
        }
    }
}
