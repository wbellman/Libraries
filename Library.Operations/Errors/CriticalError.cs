using System.Diagnostics.CodeAnalysis;

namespace Library.Operations.Errors;

/// <summary>Something went wrong that the caller can't fix, usually an exception caught by <c>Attempt</c>.</summary>
public class CriticalError(
    string message,
    Exception? caughtException = null,
    Severity severity = Severity.Critical,
    [CallerMemberName] string? caller = null,
    [CallerFilePath] string? filename = null,
    [CallerLineNumber] int lineNumber = -1
) : Error(
    message, severity, caller, filename, lineNumber
)
{
    public Exception? CaughtException { get; } = caughtException;

    [MemberNotNullWhen(true, nameof(CaughtException))]
    public bool Excepted => CaughtException is not null;

    public override string ToString()
        => Excepted
            ? $"{base.ToString()} (EXCEPTED)\n EXCEPTION => {CaughtException}"
            : base.ToString();
}
