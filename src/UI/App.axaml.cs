using System;
using System.Collections.Generic;
using System.IO;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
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
            decimal? defaultRunSpeedDecimal;
            try
            {
                defaultRunSpeedDecimal = (decimal)defaultRunSpeed;
                if (defaultRunSpeedDecimal == 0m)
                {
                    defaultRunSpeedDecimal = null;
                    warnings.Add("Giá trị defaultRunSpeed quá nhỏ. Phiên chạy vẫn sử dụng tốc độ đã cấu hình.");
                }
            }
            catch (OverflowException)
            {
                defaultRunSpeedDecimal = null;
                warnings.Add("Giá trị defaultRunSpeed vượt quá phạm vi hiển thị. Phiên chạy vẫn sử dụng tốc độ đã cấu hình.");
            }

            IGraphStorage storage = new JsonGraphStorage(config.DataDirectory);
            var runController = new AlgorithmRunController(config.DefaultRunSpeed);
            var editor = new GraphEditorController(runController);
            var saveController = new SaveGraphController(storage, editor);
            var openController = new OpenGraphController(storage, editor);
            var algorithms = new IGraphAlgorithm[]
            {
                new BfsAlgorithm(),
                new DfsAlgorithm(),
                new DijkstraAlgorithm(),
                new AStarAlgorithm(),
                new EdmondsKarpAlgorithm()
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
