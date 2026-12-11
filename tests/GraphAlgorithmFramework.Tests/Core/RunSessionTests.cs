using GraphAlgorithmFramework.Core.Graphs;
using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Tests.Core;

public sealed class RunSessionTests
{
    private sealed class FakeAlgorithm : IGraphAlgorithm
    {
        private readonly Action<IReadOnlyGraph, RunParameters>? validate;
        private readonly Func<IReadOnlyGraph, RunParameters, AlgorithmRunOutcome> run;

        public string Name => "Fake";
        public bool RequiresTarget => false;
        public Pseudocode Pseudocode { get; }

        public FakeAlgorithm(
            Pseudocode pseudocode,
            Func<IReadOnlyGraph, RunParameters, AlgorithmRunOutcome> run,
            Action<IReadOnlyGraph, RunParameters>? validate = null)
        {
            Pseudocode = pseudocode;
            this.run = run;
            this.validate = validate;
        }

        public void ValidateInput(IReadOnlyGraph graph, RunParameters parameters)
        {
            validate?.Invoke(graph, parameters);
        }

        public AlgorithmRunOutcome Run(IReadOnlyGraph graph, RunParameters parameters) =>
            run(graph, parameters);
    }

    private static Graph CreateSampleGraph()
    {
        var graph = new Graph("Sample", isDirected: false, isWeighted: false);
        graph.AddVertex("A", 0, 0);
        graph.AddVertex("B", 10, 0);
        graph.AddEdge("A", "B", 1);
        return graph;
    }

    private static FakeAlgorithm CreateTwoStepAlgorithm()
    {
        var pseudocode = new Pseudocode(new[] { "Dòng 0", "Dòng 1" });
        return new FakeAlgorithm(
            pseudocode,
            (_, _) => new AlgorithmRunOutcome(
                new IStepCommand[]
                {
                    new Step(1, 0, "Xét đỉnh A.", new StepChange[]
                    {
                        new StructureNameChange(string.Empty, "Queue"),
                        new VertexStatusChange("A", VertexStatus.Unvisited, VertexStatus.Visiting),
                        new StructureItemChange(StructureOperation.Insert, 0, "A")
                    }),
                    new Step(2, 1, "Hoàn tất đỉnh A.", new StepChange[]
                    {
                        new VertexStatusChange("A", VertexStatus.Visiting, VertexStatus.Finished),
                        new StructureItemChange(StructureOperation.Remove, 0, "A")
                    })
                },
                new TraversalResult(new[] { "A", "B" })));
    }

    [Fact]
    public void RunParameters_TrimsSourceAndNormalizesBlankTarget()
    {
        // Given / When
        var p1 = new RunParameters(" A ", " B ");
        var p2 = new RunParameters("A", "   ");
        var p3 = new RunParameters("A", null);

        // Then
        Assert.Equal("A", p1.Source);
        Assert.Equal("B", p1.Target);
        Assert.Null(p2.Target);
        Assert.Null(p3.Target);
        Assert.Throws<ArgumentNullException>(() => new RunParameters(null!, null));
        Assert.Throws<RunRuleException>(() => new RunParameters("   ", null));
    }

    [Fact]
    public void Results_FormatSummaryAndRejectInvalidArguments()
    {
        // Given
        var orderSource = new List<string> { "A", "B" };
        var traversal = new TraversalResult(orderSource);
        var emptyTraversal = new TraversalResult(Array.Empty<string>());
        var foundPath = new PathResult(new[] { "A", "B" }, 3.5, found: true);
        var missingPath = new PathResult(Array.Empty<string>(), 0, found: false);

        // When
        orderSource.Clear();

        // Then
        Assert.Equal(new[] { "A", "B" }, traversal.VisitOrder);
        Assert.Contains("A -> B", traversal.GetSummary());
        Assert.Empty(emptyTraversal.VisitOrder);
        Assert.False(string.IsNullOrWhiteSpace(emptyTraversal.GetSummary()));
        Assert.True(foundPath.Found);
        Assert.Equal(3.5, foundPath.TotalWeight);
        Assert.Equal(new[] { "A", "B" }, foundPath.Path);
        Assert.Contains("A -> B", foundPath.GetSummary());
        Assert.False(missingPath.Found);
        Assert.Empty(missingPath.Path);
        Assert.False(string.IsNullOrWhiteSpace(missingPath.GetSummary()));

        Assert.Throws<ArgumentNullException>(() => new TraversalResult(null!));
        Assert.Throws<ArgumentException>(() => new TraversalResult(new[] { "A", " " }));
        Assert.Throws<ArgumentNullException>(() => new PathResult(null!, 0, false));
        Assert.Throws<ArgumentException>(() => new PathResult(Array.Empty<string>(), 1, found: true));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PathResult(new[] { "A" }, double.NaN, found: true));
        Assert.Throws<ArgumentException>(() => new PathResult(new[] { "A" }, 0, found: false));
    }

    [Fact]
    public void AlgorithmRunOutcome_CopiesStepsAndRejectsNulls()
    {
        // Given
        var stepsSource = new List<IStepCommand> { new Step(1, 0, "Bước 1.", Array.Empty<StepChange>()) };
        var result = new TraversalResult(new[] { "A" });
        var outcome = new AlgorithmRunOutcome(stepsSource, result);

        // When
        stepsSource.Clear();

        // Then
        Assert.Single(outcome.Steps);
        Assert.Same(result, outcome.Result);
        Assert.Throws<ArgumentNullException>(() => new AlgorithmRunOutcome(null!, result));
        Assert.Throws<ArgumentNullException>(() => new AlgorithmRunOutcome(Array.Empty<IStepCommand>(), null!));
        Assert.Throws<ArgumentException>(() => new AlgorithmRunOutcome(new IStepCommand[] { null! }, result));
    }

    [Fact]
    public void Constructor_InitializesStepZeroAndValidatesRules()
    {
        // Given
        var graph = CreateSampleGraph();
        var algo = CreateTwoStepAlgorithm();
        var parameters = new RunParameters("A", null);
        var runCalled = false;
        var rejectingAlgo = new FakeAlgorithm(
            new Pseudocode(new[] { "L0" }),
            (_, _) =>
            {
                runCalled = true;
                return new AlgorithmRunOutcome(Array.Empty<IStepCommand>(), new TraversalResult(Array.Empty<string>()));
            },
            (_, _) => throw new RunRuleException("Đầu vào sai."));
        var emptyStepsAlgo = new FakeAlgorithm(
            new Pseudocode(new[] { "L0" }),
            (_, _) => new AlgorithmRunOutcome(Array.Empty<IStepCommand>(), new TraversalResult(Array.Empty<string>())));
        var badNumberAlgo = new FakeAlgorithm(
            new Pseudocode(new[] { "L0" }),
            (_, _) => new AlgorithmRunOutcome(
                new IStepCommand[] { new Step(2, 0, "Sai thứ tự.", Array.Empty<StepChange>()) },
                new TraversalResult(Array.Empty<string>())));
        var badLineAlgo = new FakeAlgorithm(
            new Pseudocode(new[] { "L0" }),
            (_, _) => new AlgorithmRunOutcome(
                new IStepCommand[] { new Step(1, 5, "Sai dòng mã giả.", Array.Empty<StepChange>()) },
                new TraversalResult(Array.Empty<string>())));

        // When
        var session = new RunSession(graph, algo, parameters, 1.5);

        // Then
        Assert.Equal(0, session.Position);
        Assert.Equal(2, session.TotalSteps);
        Assert.Equal(1.5, session.Speed);
        Assert.Equal(RunSessionStatus.Ready, session.Status);
        Assert.Null(session.GetCurrentStep());
        Assert.True(session.CanNext());
        Assert.False(session.CanPrevious());
        Assert.Equal(VertexStatus.Unvisited, session.RunState.VertexStatuses["A"]);
        Assert.Equal(VertexStatus.Unvisited, session.RunState.VertexStatuses["B"]);

        Assert.Throws<ArgumentNullException>(() => new RunSession(null!, algo, parameters, 1));
        Assert.Throws<ArgumentNullException>(() => new RunSession(graph, null!, parameters, 1));
        Assert.Throws<ArgumentNullException>(() => new RunSession(graph, algo, null!, 1));
        Assert.Throws<RunRuleException>(() => new RunSession(graph, algo, parameters, 0));
        Assert.Throws<RunRuleException>(() => new RunSession(graph, algo, parameters, -1));
        Assert.Throws<RunRuleException>(() => new RunSession(graph, algo, parameters, double.NaN));
        Assert.Throws<RunRuleException>(() => new RunSession(graph, algo, parameters, double.PositiveInfinity));
        Assert.Throws<RunRuleException>(() => new RunSession(graph, rejectingAlgo, parameters, 1));
        Assert.False(runCalled);
        Assert.Throws<RunRuleException>(() => new RunSession(graph, badNumberAlgo, parameters, 1));
        Assert.Throws<RunRuleException>(() => new RunSession(graph, badLineAlgo, parameters, 1));

        // Phiên 0 bước: ở mốc 0 đồng thời là mốc n nên không thể Start()
        var zeroStepSession = new RunSession(graph, emptyStepsAlgo, parameters, 1);
        Assert.Equal(0, zeroStepSession.TotalSteps);
        Assert.False(zeroStepSession.CanNext());
        Assert.Throws<RunRuleException>(() => zeroStepSession.Start());
    }

    [Fact]
    public void NextAndPrevious_RespectBoundsAndRestoreStepZeroState()
    {
        // Given
        var session = new RunSession(CreateSampleGraph(), CreateTwoStepAlgorithm(), new RunParameters("A", null), 1);

        // When / Then (ở mốc 0 không lùi được)
        Assert.Throws<RunRuleException>(() => session.Previous());

        // When
        session.Next();
        // Then
        Assert.Equal(1, session.Position);
        Assert.Equal(1, session.GetCurrentStep()!.Number);
        Assert.Equal(VertexStatus.Visiting, session.RunState.VertexStatuses["A"]);
        Assert.Equal(new[] { "A" }, session.RunState.StructureContents);

        // When
        session.Next();
        // Then
        Assert.Equal(2, session.Position);
        Assert.Equal(2, session.GetCurrentStep()!.Number);
        Assert.Equal(VertexStatus.Finished, session.RunState.VertexStatuses["A"]);
        Assert.Empty(session.RunState.StructureContents);
        Assert.False(session.CanNext());
        Assert.Throws<RunRuleException>(() => session.Next());

        // When
        session.Previous();
        // Then
        Assert.Equal(1, session.Position);
        Assert.Equal(VertexStatus.Visiting, session.RunState.VertexStatuses["A"]);
        Assert.Equal(new[] { "A" }, session.RunState.StructureContents);

        // When
        session.Previous();
        // Then
        Assert.Equal(0, session.Position);
        Assert.Null(session.GetCurrentStep());
        Assert.Equal(VertexStatus.Unvisited, session.RunState.VertexStatuses["A"]);
        Assert.Equal(string.Empty, session.RunState.StructureName);
        Assert.Empty(session.RunState.StructureContents);
    }

    [Fact]
    public void AutoPlay_BlocksManualStepsAndPausesWhenReachingEnd()
    {
        // Given
        var session = new RunSession(CreateSampleGraph(), CreateTwoStepAlgorithm(), new RunParameters("A", null), 1);

        // When (gọi Start lần hai khi đang Running vẫn giữ Running, không báo lỗi)
        session.Start();
        session.Start();
        // Then
        Assert.Equal(RunSessionStatus.Running, session.Status);
        Assert.Throws<RunRuleException>(() => session.Next());
        Assert.Throws<RunRuleException>(() => session.Previous());

        // When
        var step1 = session.AdvanceAutomatically();
        // Then
        Assert.True(step1);
        Assert.Equal(1, session.Position);
        Assert.Equal(RunSessionStatus.Running, session.Status);

        // When
        var step2 = session.AdvanceAutomatically();
        // Then
        Assert.True(step2);
        Assert.Equal(2, session.Position);
        Assert.Equal(RunSessionStatus.Paused, session.Status);
        Assert.False(session.AdvanceAutomatically());
        Assert.Throws<RunRuleException>(() => session.Start());

        // When (sau khi chạm mốc n, phiên ở Paused nên vẫn lùi được)
        session.Previous();
        // Then
        Assert.Equal(1, session.Position);
    }

    [Fact]
    public void PauseStopAndSetSpeed_FollowStatusRules()
    {
        // Given
        var session = new RunSession(CreateSampleGraph(), CreateTwoStepAlgorithm(), new RunParameters("A", null), 1);

        // When (Pause ở Ready không lỗi và giữ nguyên Ready)
        session.Pause();
        // Then
        Assert.Equal(RunSessionStatus.Ready, session.Status);
        Assert.False(session.AdvanceAutomatically());

        // When
        session.Start();
        session.SetSpeed(2.5);
        // Then
        Assert.Equal(2.5, session.Speed);
        Assert.Throws<RunRuleException>(() => session.SetSpeed(0));
        Assert.Throws<RunRuleException>(() => session.SetSpeed(double.NaN));
        Assert.Equal(2.5, session.Speed);

        // When
        session.Pause();
        session.Pause();
        // Then
        Assert.Equal(RunSessionStatus.Paused, session.Status);

        // When
        session.Stop();
        session.Stop();
        // Then
        Assert.Equal(RunSessionStatus.Stopped, session.Status);
        Assert.False(session.AdvanceAutomatically());
        Assert.Throws<RunRuleException>(() => session.Next());
        Assert.Throws<RunRuleException>(() => session.Previous());
        Assert.Throws<RunRuleException>(() => session.Start());
        Assert.Throws<RunRuleException>(() => session.Pause());
        Assert.Throws<RunRuleException>(() => session.SetSpeed(1));
    }
}
