using System.Text.Json;
using GraphAlgorithmFramework.Application.Graphs;
using GraphAlgorithmFramework.Core.Graphs;

namespace GraphAlgorithmFramework.Infrastructure;

public sealed class JsonGraphStorage : IGraphStorage
{
    private const string Extension = ".json";
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    private readonly string dataDirectory;

    public JsonGraphStorage(string dataDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dataDirectory);
        this.dataDirectory = dataDirectory;
    }

    public void Save(IReadOnlyGraph graph, string fileName)
    {
        ArgumentNullException.ThrowIfNull(graph);
        var path = ResolvePath(fileName);

        var dto = new GraphDto
        {
            Name = graph.Name,
            IsDirected = graph.IsDirected,
            IsWeighted = graph.IsWeighted,
            Vertices = graph.Vertices.Select(v => new VertexDto { Label = v.Label, X = v.X, Y = v.Y }).ToList(),
            Edges = graph.Edges.Select(e => new EdgeDto { From = e.From.Label, To = e.To.Label, Weight = e.Weight }).ToList()
        };

        var tempPath = path + ".tmp";
        try
        {
            Directory.CreateDirectory(dataDirectory);
            File.WriteAllText(tempPath, JsonSerializer.Serialize(dto, Options));
            File.Move(tempPath, path, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
            throw new GraphStorageException($"Không lưu được tệp '{fileName}',", ex);
        }
    }

    public Graph Load(string fileName)
    {
        var path = ResolvePath(fileName);

        GraphDto? dto;
        try
        {
            dto = JsonSerializer.Deserialize<GraphDto>(File.ReadAllText(path), Options);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new GraphFileFormatException($"Không đọc được tệp '{fileName}'.", ex);
        }
        catch (JsonException ex)
        {
            throw new GraphFileFormatException($"Tệp '{fileName}' không đúng định dạng JSON.", ex);
        }

        if (dto?.Name is null || dto.IsDirected is null || dto.IsWeighted is null
            || dto.Vertices is null || dto.Edges is null
            || dto.Vertices.Any(v => v?.Label is null || v.X is null || v.Y is null)
            || dto.Edges.Any(e => e?.From is null || e.To is null || e.Weight is null))
        {
            throw new GraphFileFormatException($"Tệp '{fileName}' thiếu trường dữ liệu bắt buộc");
        }

        try
        {
            var graph = new Graph(dto.Name, dto.IsDirected.Value, dto.IsWeighted.Value);
            foreach (var vertex in dto.Vertices)
            {
                graph.AddVertex(vertex.Label!, vertex.X!.Value, vertex.Y!.Value);
            }

            foreach (var edge in dto.Edges)
            {
                graph.AddEdge(edge.From!, edge.To!, edge.Weight!.Value);
            }

            return graph;
        }
        catch (GraphRuleException ex)
        {
            throw new GraphFileFormatException($"Tệp '{fileName}' vi phạm quy tắc đồ thị: {ex.Message}.", ex);
        }
    }

    public IReadOnlyList<string> ListFiles()
    {
        if (!Directory.Exists(dataDirectory))
        {
            return Array.Empty<string>();
        }

        try
        {
            return Directory.GetFiles(dataDirectory)
                .Where(path => path.EndsWith(Extension, StringComparison.OrdinalIgnoreCase))
                .Select(path => Path.GetFileName(path))
                .Order(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new GraphStorageException("Không đọc được danh sách tệp đồ thị.", ex);
        }
    }

    public bool Exists(string fileName) => File.Exists(ResolvePath(fileName));

    private string ResolvePath(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new GraphFileNameException("Tên tệp không được để trống.");
        }

        var name = fileName.Trim();
        if (name is "." or ".."
            || name.Contains('/') || name.Contains('\\')
            || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0
            || Path.GetFileName(name) != name)
        {
            throw new GraphFileNameException($"Tên tệp '{fileName}' không hợp lệ.");
        }

        if (!name.EndsWith(Extension, StringComparison.OrdinalIgnoreCase))
        {
            name += Extension;
        }

        if (name.Equals(Extension, StringComparison.OrdinalIgnoreCase))
        {
            throw new GraphFileNameException($"Tên tệp '{fileName}' không hợp lệ.");
        }

        return Path.Combine(dataDirectory, name);
    }

    private sealed class GraphDto
    {
        public string? Name { get; set; }
        public bool? IsDirected { get; set; }
        public bool? IsWeighted { get; set; }
        public List<VertexDto>? Vertices { get; set; }
        public List<EdgeDto>? Edges { get; set; }
    }

    private sealed class VertexDto
    {
        public string? Label { get; set; }
        public double? X { get; set; }
        public double? Y { get; set; }
    }

    private sealed class EdgeDto
    {
        public string? From { get; set; }
        public string? To { get; set; }
        public double? Weight { get; set; }
    }
}
