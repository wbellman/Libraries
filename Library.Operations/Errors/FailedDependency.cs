namespace Library.Operations.Errors;

public class FailedDependency(
    string dependency,
    Error cause,
    Severity severity = Severity.Error,
    [CallerMemberName] string? caller = null,
    [CallerFilePath] string? filename = null,
    [CallerLineNumber] int lineNumber = -1
) : Error(
    $"{dependency} failed: {cause.Message}",
    severity, caller, filename, lineNumber, cause
)
{
    public string Dependency { get; } = dependency;
}
