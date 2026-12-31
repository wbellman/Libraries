using Library.Operations.Errors;
using Library.Operations.Outcomes;

namespace Library.Operations.Functions;

/// <summary>Short forms for creating outcomes, meant for <c>using static</c>.</summary>
public static class Outcomes
{
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    public static Outcome<T> Success<T>(T value)
        where T : notnull
        => Outcome<T>.Success(value);

    public static Outcome<T> Failure<T>(Error error)
        where T : notnull
        => Outcome<T>.Failure(error);

    /// <summary>Succeeds with <paramref name="item"/>, or fails with <see cref="IsNull{T}"/> when it's null.</summary>
    public static Outcome<T> IsNotNull<T>(
        T? item,
        Severity severity = Severity.Error,
        [CallerMemberName] string? caller = null,
        [CallerFilePath] string? filename = null,
        [CallerLineNumber] int lineNumber = -1)
        where T : class
        => item is null
            ? Failure<T>(new IsNull<T>(null, severity, caller, filename, lineNumber))
            : Success(item);

    public static Outcome<T> IsNotNull<T>(
        T? item,
        Severity severity = Severity.Error,
        [CallerMemberName] string? caller = null,
        [CallerFilePath] string? filename = null,
        [CallerLineNumber] int lineNumber = -1)
        where T : struct
        => item is null
            ? Failure<T>(new IsNull<T>(null, severity, caller, filename, lineNumber))
            : Success(item.Value);

    /// <summary>A placeholder for a method that isn't implemented yet. It always fails with <see cref="StubMethod"/>.</summary>
    public static Outcome<T> StubAs<T>([CallerMemberName] string? caller = null)
        where T : notnull
        => Failure<T>(new StubMethod(Severity.Warning, caller));
}
