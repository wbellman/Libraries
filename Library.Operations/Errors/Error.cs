using Library.Operations.Errors.Models;

namespace Library.Operations.Errors;

public abstract class Error(
    string message,
    Severity severity,
    string? caller,
    string? filename,
    int lineNumber,
    Error? cause = null
)
{
    public string Message { get; init; } = message;
    public Severity Severity { get; init; } = severity;
    public Callsite Callsite { get; init; } = new(caller, filename, lineNumber);

    public Error? Cause { get; init; } = cause;

    /// <summary>This error first, the root cause last.</summary>
    public IEnumerable<Error> Chain()
    {
        for (var error = this; error is not null; error = error.Cause)
        {
            yield return error;
        }
    }

    public override string ToString()
        => $"{Severity}: {Message} at {Callsite}";
}
