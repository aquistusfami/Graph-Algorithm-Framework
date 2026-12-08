using GraphAlgorithmFramework.Application.Graphs;
using GraphAlgorithmFramework.Application.Runs;
using GraphAlgorithmFramework.Core.Graphs;

namespace GraphAlgorithmFramework.Tests.Application;

public sealed class GraphControllerTests
{
    private readonly GraphEditorController editor = new(new AlgorithmRunController(1.0));
    private readonly FakeGraphStorage storage = new();

    [Fact]
    public void GraphEditor_InitiallyHasEmptyDefaultGraphWithoutUnsavedChanges()
    {
        Assert.Equal("Untitled", editor.CurrentGraph.Name);
        Assert.False(editor.CurrentGraph.IsDirected);
        Assert.False(editor.CurrentGraph.IsWeighted);
        Assert.True(editor.CurrentGraph.IsEmpty());
        Assert.False(editor.HasUnsavedChanges);
    }

    [Fact]
    public void GraphEditor_AddVertex_MarksGraphAsChanged()
    {
        editor.AddVertex(10, 20);

        var vertex = Assert.Single(editor.CurrentGraph.Vertices);
        Assert.Equal(10, vertex.X);
        Assert.Equal(20, vertex.Y);
        Assert.True(editor.HasUnsavedChanges);
    }

    [Fact]
    public void GraphEditor_InvalidMove_PreservesPositionAndSavedState()
    {
        editor.AddVertex(10, 20);
        editor.MarkSaved();
        var vertex = Assert.Single(editor.CurrentGraph.Vertices);

        Assert.Throws<GraphRuleException>(
            () => editor.MoveVertex(vertex.Label, 30, double.NaN));

        Assert.Equal(10, vertex.X);
        Assert.Equal(20, vertex.Y);
        Assert.False(editor.HasUnsavedChanges);
    }

    [Fact]
    public void GraphEditor_NewGraph_ReplacesGraphAndClearsUnsavedChanges()
    {
        editor.AddVertex(10, 20);

        editor.NewGraph("New graph", isDirected: true, isWeighted: true);

        Assert.Equal("New graph", editor.CurrentGraph.Name);
        Assert.True(editor.CurrentGraph.IsDirected);
        Assert.True(editor.CurrentGraph.IsWeighted);
        Assert.True(editor.CurrentGraph.IsEmpty());
        Assert.False(editor.HasUnsavedChanges);
    }

    [Fact]
    public void SaveGraph_EmptyGraph_RejectsSaveWithoutCallingStorage()
    {
        var controller = new SaveGraphController(storage, editor);

        Assert.Throws<GraphRuleException>(() => controller.Save("empty.json"));

        Assert.Null(storage.SavedGraph);
        Assert.Null(storage.SavedFileName);
    }

    [Fact]
    public void SaveGraph_Success_SavesCurrentGraphAndClearsUnsavedChanges()
    {
        editor.AddVertex(10, 20);
        var controller = new SaveGraphController(storage, editor);

        controller.Save("demo.json");

        Assert.Same(editor.CurrentGraph, storage.SavedGraph);
        Assert.Equal("demo.json", storage.SavedFileName);
        Assert.False(editor.HasUnsavedChanges);
    }

    [Fact]
    public void SaveGraph_StorageFailure_PreservesGraphAndUnsavedChanges()
    {
        editor.AddVertex(10, 20);
        var originalGraph = editor.CurrentGraph;
        var error = new GraphStorageException("Cannot save", new IOException());
        storage.SaveError = error;
        var controller = new SaveGraphController(storage, editor);

        var exception = Assert.Throws<GraphStorageException>(
            () => controller.Save("demo.json"));

        Assert.Same(error, exception);
        Assert.Same(originalGraph, editor.CurrentGraph);
        Assert.Single(editor.CurrentGraph.Vertices);
        Assert.True(editor.HasUnsavedChanges);
    }

    [Fact]
    public void OpenGraph_Success_ReplacesGraphAndClearsUnsavedChanges()
    {
        editor.AddVertex(10, 20);
        var loadedGraph = new Graph("Loaded graph", isDirected: true, isWeighted: true);
        loadedGraph.AddVertex("A", 30, 40);
        storage.GraphToLoad = loadedGraph;
        var controller = new OpenGraphController(storage, editor);

        controller.Open("loaded.json");

        Assert.Equal("loaded.json", storage.LoadedFileName);
        Assert.Same(loadedGraph, editor.CurrentGraph);
        Assert.Equal("A", Assert.Single(editor.CurrentGraph.Vertices).Label);
        Assert.False(editor.HasUnsavedChanges);
    }

    [Fact]
    public void OpenGraph_StorageFailure_PreservesGraphAndUnsavedChanges()
    {
        editor.AddVertex(10, 20);
        var originalGraph = editor.CurrentGraph;
        var error = new GraphFileFormatException("Invalid graph file");
        storage.LoadError = error;
        var controller = new OpenGraphController(storage, editor);

        var exception = Assert.Throws<GraphFileFormatException>(
            () => controller.Open("broken.json"));

        Assert.Same(error, exception);
        Assert.Same(originalGraph, editor.CurrentGraph);
        Assert.Single(editor.CurrentGraph.Vertices);
        Assert.True(editor.HasUnsavedChanges);
    }

    private sealed class FakeGraphStorage : IGraphStorage
    {
        public IReadOnlyGraph? SavedGraph { get; private set; }
        public string? SavedFileName { get; private set; }
        public string? LoadedFileName { get; private set; }
        public Graph? GraphToLoad { get; set; }
        public GraphStorageException? SaveError { get; set; }
        public GraphFileFormatException? LoadError { get; set; }

        public void Save(IReadOnlyGraph graph, string fileName)
        {
            SavedGraph = graph;
            SavedFileName = fileName;
            if (SaveError is not null)
            {
                throw SaveError;
            }
        }

        public Graph Load(string fileName)
        {
            LoadedFileName = fileName;
            if (LoadError is not null)
            {
                throw LoadError;
            }

            return GraphToLoad ?? throw new InvalidOperationException("No graph configured for loading.");
        }

        public IReadOnlyList<string> ListFiles() => Array.Empty<string>();
        public bool Exists(string fileName) => false;
    }
}
