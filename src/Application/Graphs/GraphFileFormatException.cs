namespace GraphAlgorithmFramework.Application.Graphs;

public sealed class GraphFileFormatException : Exception
{
    public GraphFileFormatException(string message) : base(message)
    {

    }

    public GraphFileFormatException(string message, Exception innerException) : base(message, innerException)
    {

    }
}
