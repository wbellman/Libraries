namespace Library.Operations.Errors;

public class Unavailable(
    string message,
    Severity severity = Severity.Error,
    [CallerMemberName] string? caller = null,
    [CallerFilePath] string? filename = null,
    [CallerLineNumber] int lineNumber = -1
) : Error(
    message, severity, caller, filename, lineNumber
);
