namespace LisBackend.Exceptions;

/// <summary>Thrown when a request clashes with existing data (returns HTTP 409).</summary>
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}
