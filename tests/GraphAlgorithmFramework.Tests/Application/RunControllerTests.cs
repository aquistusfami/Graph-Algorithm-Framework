using GraphAlgorithmFramework.Application.Graphs;
using GraphAlgorithmFramework.Application.Runs;
using GraphAlgorithmFramework.Core.Algorithms;
using GraphAlgorithmFramework.Core.Graphs;
using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Tests.Application;

public sealed class RunControllerTests
{
    private sealed class StubGraphStorage : IGraphStorage
    {
        public void Save(IReadOnlyGraph graph, string fileName) { }
        public Graph Load(string fileName) => new Graph("Loaded", false, false);
        public bool Exists(string fileName) => true;
        public IReadOnlyList<string> ListFiles() => Array.Empty<string>();
    }

    private static Graph CreateTwoVertexGraph()
    {
        var graph = new Graph("Tiny", isDirected: false, isWeighted: false);
        graph.AddVertex("A", 0, 0);
        graph.AddVertex("B", 10, 0);
        graph.AddEdge("A", "B", 1);
        return graph;
    }

    [Fact]
    public void AlgorithmSelectionController_CopiesAlgorithmsAndValidatesInput()
    {
        // Given
        var source = new List<IGraphAlgorithm>
        {
            new BfsAlgorithm(),
            new DfsAlgorithm(),
            new DijkstraAlgorithm()
        };
        var controller = new AlgorithmSelectionController(source);

        // When
        source.Clear();
        var algorithms = controller.GetAlgorithms();
        var parameters = controller.CreateParameters(" A ", "   ");

        // Then
        Assert.Equal(new[] { "BFS", "DFS", "Dijkstra" }, algorithms.Select(a => a.Name));
        Assert.Equal("A", parameters.Source);
        Assert.Null(parameters.Target);
        Assert.Throws<ArgumentNullException>(() => new AlgorithmSelectionController(null!));
        Assert.Throws<ArgumentException>(() => new AlgorithmSelectionController(Array.Empty<IGraphAlgorithm>()));
        Assert.Throws<ArgumentException>(() => new AlgorithmSelectionController(new IGraphAlgorithm[] { null! }));
    }

    [Fact]
    public void AlgorithmRunController_RejectsCommandsWithoutSessionAndSecondSession()
    {
        // Given
        var runController = new AlgorithmRunController(1.0);
        var graph = CreateTwoVertexGraph();
        var bfs = new BfsAlgorithm();
        var parameters = new RunParameters("A", null);

        // When / Then (chưa có phiên chạy)
        Assert.False(runController.HasSession);
        Assert.Null(runController.GetRunState());
        Assert.Equal((false, true), runController.AdvanceAutomatically());
        Assert.Throws<RunRuleException>(() => runController.Next());
        Assert.Throws<RunRuleException>(() => runController.Previous());
        Assert.Throws<RunRuleException>(() => runController.Start());
        Assert.Throws<RunRuleException>(() => runController.Pause());
        Assert.Throws<RunRuleException>(() => runController.SetSpeed(2));
        Assert.Throws<RunRuleException>(() => runController.EndSession());

        // When (tạo phiên lần đầu)
        runController.CreateSession(graph, bfs, parameters);

        // Then (tạo phiên thứ hai bị từ chối)
        Assert.True(runController.HasSession);
        Assert.Throws<RunRuleException>(() => runController.CreateSession(graph, bfs, parameters));
    }

    [Fact]
    public void GraphEditorAndOpenControllers_LockedDuringSessionAndUnlockedAfterStop()
    {
        // Given
        var runController = new AlgorithmRunController(1.0);
        var sessionController = new RunSessionController(runController);
        var stateController = new RunStateController(runController);
        var editor = new GraphEditorController(runController);
        var openController = new OpenGraphController(new StubGraphStorage(), editor);
        editor.AddVertex(0, 0); // V1
        editor.AddVertex(10, 0); // V2
        editor.AddEdge("V1", "V2", 1);

        // When (bắt đầu phiên chạy)
        runController.CreateSession(editor.CurrentGraph, new BfsAlgorithm(), new RunParameters("V1", null));

        // Then (khóa mọi thao tác soạn và mở đồ thị theo QT3)
        Assert.Throws<RunRuleException>(() => editor.AddVertex(20, 0));
        Assert.Throws<RunRuleException>(() => editor.RemoveVertex("V1"));
        Assert.Throws<RunRuleException>(() => editor.NewGraph("Other", false, false));
        Assert.Throws<RunRuleException>(() => openController.Open("sample.json"));

        // When (dừng phiên chạy)
        sessionController.Stop();

        // Then (mở lại quyền soạn và xóa hiển thị phiên)
        Assert.False(runController.HasSession);
        Assert.Null(stateController.GetRunState());
        editor.AddVertex(20, 0);
        Assert.Equal(3, editor.CurrentGraph.Vertices.Count);
    }

    [Fact]
    public void RunStateController_SnapshotAtStepZeroMiddleAndEnd_IsConsistentAndIsolated()
    {
        // Given
        var runController = new AlgorithmRunController(1.0);
        var sessionController = new RunSessionController(runController);
        var stateController = new RunStateController(runController);
        var eventCount = 0;
        sessionController.StateChanged += (_, _) => eventCount++;
        runController.CreateSession(CreateTwoVertexGraph(), new BfsAlgorithm(), new RunParameters("A", null));

        // When (đọc mốc 0)
        var stepZero = stateController.GetRunState();

        // Then
        Assert.NotNull(stepZero);
        Assert.Equal(0, stepZero.Position);
        Assert.Equal(RunSessionStatus.Ready, stepZero.Status);
        Assert.Null(stepZero.HighlightedLine);
        Assert.Equal("Chưa bắt đầu", stepZero.Explanation);
        Assert.Null(stepZero.ResultSummary);
        Assert.Equal(VertexStatus.Unvisited, stepZero.VertexStatuses["A"]);

        // When (tiến bước 1 -> kiểm tra snapshot mốc 0 không bị biến đổi theo)
        sessionController.Next();
        var stepOne = stateController.GetRunState()!;

        // Then
        Assert.Equal(1, eventCount);
        Assert.Equal(VertexStatus.Unvisited, stepZero.VertexStatuses["A"]);
        Assert.Empty(stepZero.StructureContents);
        Assert.Equal(1, stepOne.Position);
        Assert.Equal(0, stepOne.HighlightedLine);
        Assert.Equal(VertexStatus.Queued, stepOne.VertexStatuses["A"]);
        Assert.Null(stepOne.ResultSummary);

        // When (tiến tới mốc n)
        while (stateController.GetRunState()!.Position < stepZero.TotalSteps)
        {
            sessionController.Next();
        }
        var stepLast = stateController.GetRunState()!;

        // Then (chỉ hiện ResultSummary ở mốc n)
        Assert.Equal(stepLast.TotalSteps, stepLast.Position);
        Assert.NotNull(stepLast.ResultSummary);
        Assert.Contains("A -> B", stepLast.ResultSummary);
    }

    [Fact]
    public async Task RunSessionController_AutoPlay_AdvancesToEndAndTransitionsToPaused()
    {
        // Given
        var runController = new AlgorithmRunController(defaultRunSpeed: 200.0);
        var sessionController = new RunSessionController(runController);
        var stateController = new RunStateController(runController);
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        runController.CreateSession(CreateTwoVertexGraph(), new BfsAlgorithm(), new RunParameters("A", null));

        sessionController.StateChanged += (_, _) =>
        {
            var snap = stateController.GetRunState();
            if (snap is not null && snap.Position == snap.TotalSteps && snap.Status == RunSessionStatus.Paused)
            {
                done.TrySetResult();
            }
        };

        // When
        sessionController.Play();
        await done.Task.WaitAsync(TimeSpan.FromSeconds(3));
        var finalSnapshot = stateController.GetRunState();

        // Then
        Assert.NotNull(finalSnapshot);
        Assert.Equal(finalSnapshot.TotalSteps, finalSnapshot.Position);
        Assert.Equal(RunSessionStatus.Paused, finalSnapshot.Status);
        Assert.NotNull(finalSnapshot.ResultSummary);

        sessionController.Stop();
    }

    [Fact]
    public async Task RunSessionController_ClampsExtremeSpeedAndSurvivesHandlerException()
    {
        // Given
        var runController = new AlgorithmRunController(defaultRunSpeed: 100.0);
        var sessionController = new RunSessionController(runController);
        var stateController = new RunStateController(runController);
        runController.CreateSession(CreateTwoVertexGraph(), new BfsAlgorithm(), new RunParameters("A", null));

        // When (tốc độ cực nhỏ vẫn được kẹp vào [1, int.MaxValue] ms, không ném ArgumentOutOfRangeException)
        sessionController.SetSpeed(1e-9);
        sessionController.Play();
        sessionController.Pause();

        // Then
        Assert.Equal(RunSessionStatus.Paused, stateController.GetRunState()!.Status);

        // Given (handler StateChanged chỉ ném lỗi đúng 1 lần nguyên tử trên luồng ThreadPool của timer)
        var testThreadId = Environment.CurrentManagedThreadId;
        var thrownFlag = 0;
        var handlerThrown = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var recovered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        sessionController.StateChanged += (_, _) =>
        {
            if (Environment.CurrentManagedThreadId != testThreadId)
            {
                if (Interlocked.Exchange(ref thrownFlag, 1) == 0)
                {
                    handlerThrown.TrySetResult();
                    throw new InvalidOperationException("Lỗi giả lập ở UI handler.");
                }

                if (stateController.GetRunState()?.Status == RunSessionStatus.Paused)
                {
                    recovered.TrySetResult();
                }
            }
        };

        // When
        sessionController.SetSpeed(50.0);
        sessionController.Play();
        await handlerThrown.Task.WaitAsync(TimeSpan.FromSeconds(3));
        await recovered.Task.WaitAsync(TimeSpan.FromSeconds(3));

        // Then
        Assert.Equal(RunSessionStatus.Paused, stateController.GetRunState()!.Status);
        sessionController.Stop();
    }
}
