namespace GraphAlgorithmFramework.Application.Graphs;

public sealed class OpenGraphController
{
    private readonly IGraphStorage storage;
    private readonly GraphEditorController editor;

    public OpenGraphController(IGraphStorage storage, GraphEditorController editor)
    {
        ArgumentNullException.ThrowIfNull(storage);
        ArgumentNullException.ThrowIfNull(editor);
        this.storage = storage;
        this.editor = editor;
    }

    public void Open(string fileName)
    {
        editor.EnsureCanEdit();
        var graph = storage.Load(fileName);
        editor.ReplaceGraph(graph);
    }

    public IReadOnlyList<string> ListFiles()
    {
        return storage.ListFiles();
    }
}
