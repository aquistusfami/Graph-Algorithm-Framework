using System;
using System.Collections.Generic;
using System.IO;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Documents;
using Avalonia.Markup.Xaml;
using GraphAlgorithmFramework.Application.Graphs;
using GraphAlgorithmFramework.Application.Runs;
using GraphAlgorithmFramework.Core.Algorithms;
using GraphAlgorithmFramework.Core.Runs;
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

            var warnings = new List<string>(configResult.Warnings);
            var defaultRunSpeed = config.DefaultRunSpeed;
            decimal defaultRunSpeedDecimal;
            try
            {
                defaultRunSpeedDecimal = (decimal)defaultRunSpeed;
                if (defaultRunSpeedDecimal == 0m)
                {
                    defaultRunSpeed = 1.0;
                    defaultRunSpeedDecimal = 1m;
                    warnings.Add("Giá trị defaultRunSpeed quá nhỏ, đặt mặc định về 1.");
                }
            }
            catch (OverflowException)
            {
                defaultRunSpeed = 1.0;
                defaultRunSpeedDecimal = 1m;
                warnings.Add("Giá trị defaultRunSpeed vượt quá phạm vi hiển thị, đã đặt về mặc định 1.");
            }

            IGraphStorage storage = new JsonGraphStorage(config.DataDirectory);
            var runController = new AlgorithmRunController(defaultRunSpeed);
            var editor = new GraphEditorController(runController);
            var saveController = new SaveGraphController(storage, editor);
            var openController = new OpenGraphController(storage, editor);
            var algorithms = new IGraphAlgorithm[]
            {
                new BfsAlgorithm(),
                new DfsAlgorithm(),
                new DijkstraAlgorithm()
            };
            var algorithmSelectionController = new AlgorithmSelectionController(algorithms);
            var runSessionController = new RunSessionController(runController);
            var runStateController = new RunStateController(runController);
            desktop.MainWindow = new MainWindow(
                editor,
                saveController,
                openController,
                config.DataDirectory,
                warnings,
                algorithmSelectionController,
                runController,
                runSessionController,
                runStateController,
                defaultRunSpeedDecimal
            );
        }

        base.OnFrameworkInitializationCompleted();
    }
}
