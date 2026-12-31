using Library.Operations.Errors;
using Library.Operations.Outcomes;

namespace Library.Operations.Extensions;

public static class Combining
{
    /// <summary>
    /// One success holding every value, in order. If any outcome failed, one <see cref="ComplexError"/>
    /// listing every error instead.
    /// </summary>
    public static Outcome<List<T>> Combine<T>(
        this IEnumerable<Outcome<T>> outcomes,
        Severity severity = Severity.Error,
        [CallerMemberName] string? caller = null,
        [CallerFilePath] string? filename = null,
        [CallerLineNumber] int lineNumber = -1)
        where T : notnull
    {
        var values = new List<T>();
        var errors = new List<Error>();
        foreach (var outcome in outcomes)
        {
            if (outcome.TryGetValue(out var value))
            {
                values.Add(value);
            }
            else
            {
                errors.Add(outcome.Error!);
            }
        }

        return errors.Count == 0
            ? Outcome<List<T>>.Success(values)
            : Outcome<List<T>>.Failure(new ComplexError(errors, severity, caller, filename, lineNumber));
    }

    /// <summary>Awaits every outcome together, then combines them like the synchronous version.</summary>
    /// <remarks>An exception or cancellation in any task propagates; it isn't turned into an error.</remarks>
    public static async Task<Outcome<List<T>>> Combine<T>(
        this IEnumerable<Task<Outcome<T>>> outcomes,
        Severity severity = Severity.Error,
        [CallerMemberName] string? caller = null,
        [CallerFilePath] string? filename = null,
        [CallerLineNumber] int lineNumber = -1)
        where T : notnull
        => (await Task.WhenAll(outcomes)).Combine(severity, caller, filename, lineNumber);
}
