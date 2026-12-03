using System.Text.Json;

namespace GraphAlgorithmFramework.Infrastructure;

public sealed class AppConfiguration
{
    private const double DefaultSpeed = 1.0;
    private static string DefaultDataDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "GraphAlgorithmFramework",
        "graphs"
    );

    public string DataDirectory { get; }
    public double DefaultRunSpeed { get; }

    private AppConfiguration(string dataDirectory, double defaultRunSpeed)
    {
        DataDirectory = dataDirectory;
        DefaultRunSpeed = defaultRunSpeed;
    }

    public static ConfigurationLoadResult Load(string path)
    {
        var warnings = new List<string>();
        var dataDirectory = DefaultDataDirectory;
        var speed = DefaultSpeed;

        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            return new ConfigurationLoadResult(new AppConfiguration(dataDirectory, speed), warnings);
        }

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(File.ReadAllText(path));
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            warnings.Add($"Không đọc được tệp cấu hình ({ex.Message}), dùng giá trị mặc định.");
            return new ConfigurationLoadResult(new AppConfiguration(dataDirectory, speed), warnings);
        }

        using (document)
        {
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                warnings.Add("Tệp cấu hình phải là một đối tượng JSON, dùng giá trị mặc định.");
                return new ConfigurationLoadResult(new AppConfiguration(dataDirectory, speed), warnings);
            }

            if (root.TryGetProperty("dataDirectory", out var dirElement))
            {
                var value = dirElement.ValueKind == JsonValueKind.String ? dirElement.GetString() : null;
                if (string.IsNullOrWhiteSpace(value))
                {
                    warnings.Add("Giá trị 'dataDirectory' không hợp lệ, dùng mặc định.");
                }
                else
                {
                    try
                    {
                        var baseDirectory = Path.GetDirectoryName(Path.GetFullPath(path))!;
                        dataDirectory = Path.GetFullPath(Path.Combine(baseDirectory, value.Trim()));
                    }
                    catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
                    {
                        warnings.Add("Giá trị 'dataDirectory' không hợp lệ, dùng mặc định.");
                    }
                }
            }

            if (root.TryGetProperty("defaultRunSpeed", out var speedElement))
            {
                if (speedElement.ValueKind == JsonValueKind.Number
                    && speedElement.TryGetDouble(out var value)
                    && double.IsFinite(value)
                    && value > 0)
                {
                    speed = value;
                }
                else
                {
                    warnings.Add("Giá trị 'defaultRunSpeed' phải là số hữu hạn > 0, dùng mặc định");
                }
            }
        }

        return new ConfigurationLoadResult(new AppConfiguration(dataDirectory, speed), warnings);
    }
}
