using Library.Operations.Errors;
using Library.Operations.Outcomes;

namespace Library.Operations.Extensions;

/// <summary>
/// The boundary where exceptions become errors: code that may throw (a database call, an HTTP request) runs here,
/// and everything after it composes outcomes.
/// </summary>
/// <remarks>
/// An exception becomes a <see cref="CriticalError"/> carrying it. <see cref="OperationCanceledException"/>
/// is never caught: cancellation isn't a failure of the operation, so it propagates to the caller.
/// </remarks>
public static class Attempts
{
    /// <summary>Awaits a task whose result may be null. Null becomes an <see cref="IsNull{T}"/> failure.</summary>
    public static async Task<Outcome<T>> Attempt<T>(
        this Task<T?> task,
        Severity severity = Severity.Critical,
        [CallerMemberName] string? caller = null,
        [CallerFilePath] string? filename = null,
        [CallerLineNumber] int lineNumber = -1)
        where T : class
    {
        try
        {
            var result = await task;
            return result is null
                ? Outcome<T>.Failure(new IsNull<T>(null, Severity.Error, caller, filename, lineNumber))
                : Outcome<T>.Success(result);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return Outcome<T>.Failure(Excepted(exception, severity, caller, filename, lineNumber));
        }
    }

    /// <summary>Awaits a task with a value-type result, such as a count or a flag.</summary>
    public static async Task<Outcome<T>> AttemptValue<T>(
        this Task<T> task,
        Severity severity = Severity.Critical,
        [CallerMemberName] string? caller = null,
        [CallerFilePath] string? filename = null,
        [CallerLineNumber] int lineNumber = -1)
        where T : struct
    {
        try
        {
            return Outcome<T>.Success(await task);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return Outcome<T>.Failure(Excepted(exception, severity, caller, filename, lineNumber));
        }
    }

    /// <summary>Awaits a task with no result and succeeds with <paramref name="result"/> once it completes.</summary>
    public static async Task<Outcome<T>> Attempt<T>(
        this Task task,
        T result,
        Severity severity = Severity.Critical,
        [CallerMemberName] string? caller = null,
        [CallerFilePath] string? filename = null,
        [CallerLineNumber] int lineNumber = -1)
        where T : notnull
    {
        try
        {
            await task;
            return Outcome<T>.Success(result);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return Outcome<T>.Failure(Excepted(exception, severity, caller, filename, lineNumber));
        }
    }

    public static Outcome<T> Attempt<T>(
        Func<T?> work,
        Severity severity = Severity.Critical,
        [CallerMemberName] string? caller = null,
        [CallerFilePath] string? filename = null,
        [CallerLineNumber] int lineNumber = -1)
        where T : class
    {
        try
        {
            var result = work();
            return result is null
                ? Outcome<T>.Failure(new IsNull<T>(null, Severity.Error, caller, filename, lineNumber))
                : Outcome<T>.Success(result);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return Outcome<T>.Failure(Excepted(exception, severity, caller, filename, lineNumber));
        }
    }

    private static CriticalError Excepted(Exception exception, Severity severity, string? caller, string? filename, int lineNumber)
        => new($"EXCEPTED: {exception.Message}", exception, severity, caller, filename, lineNumber);
}
