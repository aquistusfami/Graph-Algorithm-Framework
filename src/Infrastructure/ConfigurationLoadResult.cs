namespace GraphAlgorithmFramework.Infrastructure;

public sealed class ConfigurationLoadResult
{
    public AppConfiguration Configuration { get; }
    public IReadOnlyList<string> Warnings { get; }

    public ConfigurationLoadResult(AppConfiguration configuration, IReadOnlyList<string> warnings)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(warnings);
        Configuration = configuration;
        Warnings = warnings;
    }
}
