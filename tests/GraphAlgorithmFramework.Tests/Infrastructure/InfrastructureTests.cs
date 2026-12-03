using GraphAlgorithmFramework.Application.Graphs;
using GraphAlgorithmFramework.Core.Graphs;
using GraphAlgorithmFramework.Infrastructure;

namespace GraphAlgorithmFramework.Tests.Infrastructure;

public sealed class InfrastructureTests : IDisposable
{
    private readonly string tempDir = Path.Combine(Path.GetTempPath(), "gaf-test-" +
    Guid.NewGuid().ToString("N"));

    [Fact]
    public void JsonGraphStorage_SaveAndLoad_PreservesGraph()
    {
        var storage = new JsonGraphStorage(tempDir);
        var graph = new Graph("Demo", isDirected: true, isWeighted: true);
        graph.AddVertex("A", 10, 20);
        graph.AddVertex("B", 30, 40);
        graph.AddEdge("A", "B", 2.5);

        storage.Save(graph, "demo");
        var loaded = storage.Load("demo.json");

        Assert.Equal("Demo", loaded.Name);
        Assert.True(loaded.IsDirected);
        Assert.True(loaded.IsWeighted);
        Assert.Equal(2, loaded.Vertices.Count);
        var edge = Assert.Single(loaded.Edges);
        Assert.Equal("A", edge.From.Label);
        Assert.Equal("B", edge.To.Label);
        Assert.Equal(2.5, edge.Weight);
        Assert.Contains("demo.json", storage.ListFiles());
    }

    [Theory]
    [InlineData("../x")]
    [InlineData("a/b.json")]
    [InlineData(".json")]
    public void JsonGraphStorage_InvalidFileName_ThrowsGraphFileNameException(string fileName)
    {
        var storage = new JsonGraphStorage(tempDir);

        Assert.Throws<GraphFileNameException>(() => storage.Load(fileName));
    }

    [Fact]
    public void JsonGraphStorage_MissingFieldOrInvalidJson_ThrowsGraphFileFormatException()
    {
        Directory.CreateDirectory(tempDir);
        File.WriteAllText(Path.Combine(tempDir, "missing.json"),
        """{"name":"G","vertices":[],"edges":[]}""");
        File.WriteAllText(Path.Combine(tempDir, "broken.json"), "{ invalid");

        var storage = new JsonGraphStorage(tempDir);

        Assert.Throws<GraphFileFormatException>(() => storage.Load("missing.json"));
        Assert.Throws<GraphFileFormatException>(() => storage.Load("broken.json"));
    }

    [Fact]
    public void AppConfiguration_MissingFile_ReturnsDefaultsWithoutWarnings()
    {
        var result = AppConfiguration.Load(Path.Combine(tempDir, "missing-config.json"));

        Assert.False(string.IsNullOrWhiteSpace(result.Configuration.DataDirectory));
        Assert.True(result.Configuration.DefaultRunSpeed > 0);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    public void AppConfiguration_InvalidSingleKey_FallsBackOnlyThatKeyWithWarning()
    {
        Directory.CreateDirectory(tempDir);
        var configPath = Path.Combine(tempDir, "config.json");
        File.WriteAllText(configPath, """{"dataDirectory":"custom-graphs","defaultRunSpeed":-5}""");

        var result = AppConfiguration.Load(configPath);

        Assert.Equal(Path.GetFullPath(Path.Combine(tempDir, "custom-graphs")),
        result.Configuration.DataDirectory);
        Assert.Equal(1.0, result.Configuration.DefaultRunSpeed);
        Assert.Contains(result.Warnings, w => w.Contains("defaultRunSpeed"));
    }

    public void Dispose()
    {
        if (Directory.Exists(tempDir))
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }
}
