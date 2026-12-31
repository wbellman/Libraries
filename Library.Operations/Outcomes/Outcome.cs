using System.Diagnostics.CodeAnalysis;
using Library.Operations.Errors;

namespace Library.Operations.Outcomes;

/// <summary>
/// The result of an operation: either a value or an <see cref="Errors.Error"/>, never both and never neither.
/// </summary>
/// <remarks>
/// Composing outcomes never catches exceptions. Turn exceptions into errors at an explicit boundary with
/// <c>Attempt</c>. <see cref="OperationCanceledException"/> is never caught anywhere in this library.
/// </remarks>
public sealed class Outcome<T>
    where T : notnull
{
    private readonly T? value;

    private Outcome(T? value, Error? error)
    {
        this.value = value;
        Error = error;
    }

    /// <exception cref="ArgumentNullException">
    /// <paramref name="value"/> is null. A success always has a value; use <c>IsNotNull</c> for one that might be null.
    /// </exception>
    public static Outcome<T> Success(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new Outcome<T>(value, null);
    }

    public static Outcome<T> Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new Outcome<T>(default, error);
    }

    /// <summary>Set exactly when the outcome <see cref="Failed"/>.</summary>
    public Error? Error { get; }

    [MemberNotNullWhen(false, nameof(Error))]
    public bool Succeeded => Error is null;

    [MemberNotNullWhen(true, nameof(Error))]
    public bool Failed => Error is not null;

    public bool TryGetValue([MaybeNullWhen(false)] out T value)
    {
        value = this.value;
        return Succeeded;
    }

    public TResult Match<TResult>(Func<T, TResult> onSuccess, Func<Error, TResult> onFailure)
        => Failed ? onFailure(Error) : onSuccess(value!);

    /// <summary>Runs the next step on the value, or carries the error forward without running it.</summary>
    public Outcome<TNext> Next<TNext>(Func<T, Outcome<TNext>> step)
        where TNext : notnull
        => Failed ? Outcome<TNext>.Failure(Error) : step(value!);

    public Task<Outcome<TNext>> Next<TNext>(Func<T, Task<Outcome<TNext>>> step)
        where TNext : notnull
        => Failed ? Task.FromResult(Outcome<TNext>.Failure(Error)) : step(value!);

    /// <summary>Checks <paramref name="cancellation"/> before running the step, then hands it to the step.</summary>
    /// <exception cref="OperationCanceledException"><paramref name="cancellation"/> was cancelled before the step ran.</exception>
    public Task<Outcome<TNext>> Next<TNext>(
        Func<T, CancellationToken, Task<Outcome<TNext>>> step,
        CancellationToken cancellation)
        where TNext : notnull
    {
        if (Failed)
        {
            return Task.FromResult(Outcome<TNext>.Failure(Error));
        }
        cancellation.ThrowIfCancellationRequested();
        return step(value!, cancellation);
    }

    public Outcome<TNext> Map<TNext>(Func<T, TNext> map)
        where TNext : notnull
        => Failed ? Outcome<TNext>.Failure(Error) : Outcome<TNext>.Success(map(value!));

    /// <summary>Keeps the success only when <paramref name="isValid"/> holds; otherwise fails with the given error.</summary>
    public Outcome<T> Ensure(Func<T, bool> isValid, Func<T, Error> error)
        => Failed || isValid(value!) ? this : Failure(error(value!));

    /// <summary>Runs a side effect on the value, such as logging, and passes the outcome through unchanged.</summary>
    public Outcome<T> Tap(Action<T> action)
    {
        if (Succeeded)
        {
            action(value!);
        }
        return this;
    }

    public Outcome<T> TapError(Action<Error> action)
    {
        if (Failed)
        {
            action(Error);
        }
        return this;
    }

    /// <summary>Wraps a failure in a <see cref="FailedDependency"/>. A success passes through.</summary>
    public Outcome<T> AsDependency(
        string name,
        [CallerMemberName] string? caller = null,
        [CallerFilePath] string? filename = null,
        [CallerLineNumber] int lineNumber = -1)
        => Failed
            ? Failure(new FailedDependency(name, Error, Error.Severity, caller, filename, lineNumber))
            : this;

    /// <summary>Replaces a failure with whatever <paramref name="recover"/> returns. A success passes through.</summary>
    public Outcome<T> OrElse(Func<Error, Outcome<T>> recover)
        => Failed ? recover(Error) : this;

    public override string ToString()
        => Failed ? $"Failure: {Error}" : $"Success: {value}";
}
