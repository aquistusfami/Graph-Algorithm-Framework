namespace GraphAlgorithmFramework.Core.Runs;

public interface IStepCommand
{
    int Number { get; }
    int PseudocodeLineIndex { get; }
    string Explanation { get; }
    void Execute(RunState state);
    void Undo(RunState state);
}
