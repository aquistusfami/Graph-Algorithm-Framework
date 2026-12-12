namespace GraphAlgorithmFramework.Application.Runs;

public sealed class RunStateController
{
    private readonly AlgorithmRunController runController;

    public RunStateController(AlgorithmRunController runController)
    {
        ArgumentNullException.ThrowIfNull(runController);
        this.runController = runController;
    }

    public RunStateSnapshot? GetRunState() => runController.GetRunState();
}
