namespace GraphAlgorithmFramework.Application.Graphs;

public sealed class GraphStorageException : Exception
{
    public GraphStorageException(string message, Exception innerException) : base(message, innerException)
    {

    }
}
