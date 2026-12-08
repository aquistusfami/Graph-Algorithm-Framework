using System;
using System.IO;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Documents;
using Avalonia.Markup.Xaml;
using GraphAlgorithmFramework.Application.Graphs;
using GraphAlgorithmFramework.Application.Runs;
using GraphAlgorithmFramework.Infrastructure;

namespace GraphAlgorithmFramework.UI;

public partial class App : global::Avalonia.Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // tạo các lớp Infrastructure và Application để tiêm vào UI
            var configPath = Path.Combine(AppContext.BaseDirectory, "config.json");
            var configResult = AppConfiguration.Load(configPath);
            var config = configResult.Configuration;

            IGraphStorage storage = new JsonGraphStorage(config.DataDirectory);
            var runController = new AlgorithmRunController(config.DefaultRunSpeed);
            var editor = new GraphEditorController(runController);
            var saveController = new SaveGraphController(storage, editor);
            var openController = new OpenGraphController(storage, editor);

            desktop.MainWindow = new MainWindow(
                editor,
                saveController,
                openController,
                config.DataDirectory,
                configResult.Warnings
            );
        }

        base.OnFrameworkInitializationCompleted();
    }
}
