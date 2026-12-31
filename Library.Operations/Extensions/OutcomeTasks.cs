using Library.Operations.Errors;
using Library.Operations.Outcomes;

namespace Library.Operations.Extensions;

/// <summary>
/// The <see cref="Outcome{T}"/> operations, for an outcome that is still being computed.
/// Each one awaits the outcome, then behaves exactly like its synchronous version.
/// </summary>
public static class OutcomeTasks
{
    public static async Task<Outcome<TNext>> Next<T, TNext>(this Task<Outcome<T>> outcome, Func<T, Outcome<TNext>> step)
        where T : notnull
        where TNext : notnull
        => (await outcome).Next(step);

    public static async Task<Outcome<TNext>> Next<T, TNext>(this Task<Outcome<T>> outcome, Func<T, Task<Outcome<TNext>>> step)
        where T : notnull
        where TNext : notnull
        => await (await outcome).Next(step);

    /// <exception cref="OperationCanceledException"><paramref name="cancellation"/> was cancelled before the step ran.</exception>
    public static async Task<Outcome<TNext>> Next<T, TNext>(
        this Task<Outcome<T>> outcome,
        Func<T, CancellationToken, Task<Outcome<TNext>>> step,
        CancellationToken cancellation)
        where T : notnull
        where TNext : notnull
        => await (await outcome).Next(step, cancellation);

    public static async Task<Outcome<TNext>> Map<T, TNext>(this Task<Outcome<T>> outcome, Func<T, TNext> map)
        where T : notnull
        where TNext : notnull
        => (await outcome).Map(map);

    public static async Task<Outcome<T>> Ensure<T>(this Task<Outcome<T>> outcome, Func<T, bool> isValid, Func<T, Error> error)
        where T : notnull
        => (await outcome).Ensure(isValid, error);

    public static async Task<Outcome<T>> Tap<T>(this Task<Outcome<T>> outcome, Action<T> action)
        where T : notnull
        => (await outcome).Tap(action);

    public static async Task<Outcome<T>> TapError<T>(this Task<Outcome<T>> outcome, Action<Error> action)
        where T : notnull
        => (await outcome).TapError(action);

    public static async Task<Outcome<T>> AsDependency<T>(
        this Task<Outcome<T>> outcome,
        string name,
        [CallerMemberName] string? caller = null,
        [CallerFilePath] string? filename = null,
        [CallerLineNumber] int lineNumber = -1)
        where T : notnull
        => (await outcome).AsDependency(name, caller, filename, lineNumber);

    public static async Task<Outcome<T>> OrElse<T>(this Task<Outcome<T>> outcome, Func<Error, Outcome<T>> recover)
        where T : notnull
        => (await outcome).OrElse(recover);

    public static async Task<TResult> Match<T, TResult>(
        this Task<Outcome<T>> outcome,
        Func<T, TResult> onSuccess,
        Func<Error, TResult> onFailure)
        where T : notnull
        => (await outcome).Match(onSuccess, onFailure);
}
