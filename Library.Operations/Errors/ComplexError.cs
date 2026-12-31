using System.Text;

namespace Library.Operations.Errors;

/// <summary>Several errors reported together, for example when <c>Combine</c> finds more than one failure.</summary>
public class ComplexError(
    IReadOnlyList<Error> errors,
    Severity severity = Severity.Error,
    [CallerMemberName] string? caller = null,
    [CallerFilePath] string? filename = null,
    [CallerLineNumber] int lineNumber = -1
) : Error(
    Describe(errors),
    severity, caller, filename, lineNumber
)
{
    public IReadOnlyList<Error> Errors { get; } = errors;

    private static string Describe(IReadOnlyList<Error> errors)
    {
        var message = new StringBuilder();
        message.AppendLine($"Detected {errors.Count} failures:");
        foreach (var error in errors)
        {
            message.AppendLine($" -> {error.Message}");
        }
        return message.ToString();
    }
}
