using GraphAlgorithmFramework.Core.Graphs;

namespace GraphAlgorithmFramework.Application.Graphs;

public sealed class SaveGraphController
{
    private readonly IGraphStorage storage;
    private readonly GraphEditorController editor;

    public SaveGraphController(IGraphStorage storage, GraphEditorController editor)
    {
        ArgumentNullException.ThrowIfNull(storage);
        ArgumentNullException.ThrowIfNull(editor);
        this.storage = storage;
        this.editor = editor;
    }

    public void Save(string fileName)
    {
        var graph = editor.CurrentGraph;
        if (graph.IsEmpty())
        {
            throw new GraphRuleException("Chỉ lưu được đồ thị khi có ít nhất 1 đỉnh.");
        }
        storage.Save(graph, fileName);
        editor.MarkSaved();
    }

    public bool FileExists(string fileName) => storage.Exists(fileName);
}
