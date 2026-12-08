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

    [Fact]
    public void JsonGraphStorage_NullEdge_ThrowsGraphFileFormatException()
    {
        Directory.CreateDirectory(tempDir);
        File.WriteAllText(Path.Combine(tempDir, "null-edge.json"), """
        {
            "name" : "G",
            "isDirected" : false,
            "isWeighted" : false,
            "vertices": [],
            "edges": [null]
        }
        """);

        var storage = new JsonGraphStorage(tempDir);

        Assert.Throws<GraphFileFormatException>(
            () => storage.Load("null-edge.json")
        );
    }

    [Fact]
    public void JsonGraphStorage_GraphRuleViolation_ThrowsGraphFileFormatException()
    {
        Directory.CreateDirectory(tempDir);
        File.WriteAllText(Path.Combine(tempDir, "self-loop.json"), """
        {
            "name" : "G",
            "isDirected" : false,
            "isWeighted" : false,
            "vertices" : [
                { "label" : "A", "x" : 0, "y" : 0 }
            ],
            "edges" : [
                { "from": "A", "to": "A", "weight": 1}
            ]
        }
        """);

        var storage = new JsonGraphStorage(tempDir);

        var exception = Assert.Throws<GraphFileFormatException>(
            () => storage.Load("self-loop.json")
        );

        Assert.IsType<GraphRuleException>(exception.InnerException);
    }

    [Fact]
    public void JsonGraphStorage_LoadUnweightedGraph_NormalizesWeightToOne()
    {
        Directory.CreateDirectory(tempDir);
        File.WriteAllText(Path.Combine(tempDir, "unweighted.json"), """
            {
            "name": "G",
            "isDirected": false,
            "isWeighted": false,
            "vertices": [
                { "label": "A", "x": 0, "y": 0 },
                { "label": "B", "x": 10, "y": 20 }
            ],
            "edges": [
                { "from": "A", "to": "B", "weight": 5 }
            ]
            }
            """);

        var storage = new JsonGraphStorage(tempDir);

        var graph = storage.Load("unweighted.json");

        Assert.False(graph.IsWeighted);
        Assert.Equal(1, Assert.Single(graph.Edges).Weight);
    }

    [Fact]
    public void JsonGraphStorage_MissingFile_ThrowsGraphFileFormatException()
    {
        Directory.CreateDirectory(tempDir);
        var storage = new JsonGraphStorage(tempDir);

        Assert.Throws<GraphFileFormatException>(
            () => storage.Load("missing.json"));
    }

    public void Dispose()
    {
        if (Directory.Exists(tempDir))
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact]
    public void JsonGraphStorage_Exists_UsesSameNameRulesAsSaveAndLoad()
    {
        var storage = new JsonGraphStorage(tempDir);
        Assert.False(storage.Exists("demo"));
        var graph = new Graph("G", false, false);
        graph.AddVertex("A", 0, 0);
        storage.Save(graph, "demo");

        Assert.True(storage.Exists("demo"));
        Assert.True(storage.Exists(" demo.json "));
        Assert.Throws<GraphFileNameException>(() => storage.Exists("../demo"));
    }
}
