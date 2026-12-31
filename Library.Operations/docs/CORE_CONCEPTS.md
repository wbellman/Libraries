# Core concepts

[Back to the README](../README.md)

## Outcome

`Outcome<T>` holds a value or an `Error`. `T` can't be null, so a success always has a value. An operation with nothing to
return succeeds with a [goal](#goals).

> TODO(wbellman): why — returning errors as values instead of throwing.

| To | Use |
|---|---|
| Create one | `Success(value)`, `Failure<T>(error)`, `IsNotNull(item)` |
| Run the next step, which may fail | `Next` |
| Change the value | `Map` |
| Reject a value that breaks a rule | `Ensure` |
| Recover from an error | `OrElse` |
| Log without changing anything | `Tap` for the value, `TapError` for the error |
| Blame a dependency | `AsDependency` |
| Join many into one | `Combine` |
| Get the result out | `Match`, `TryGetValue` |

The steps from `Next` to `AsDependency`, and `Match`, also work on a `Task<Outcome<T>>`, so asynchronous steps chain the same way.

## Exceptions stop at `Attempt`

Chaining never catches exceptions. Code that may throw runs inside `Attempt`, which turns an exception into a
`CriticalError` and null into `IsNull`:

```csharp
await database.Ships.FirstOrDefaultAsync(isOurs).Attempt();
await database.Ships.CountAsync().AttemptValue();
Attempts.Attempt(() => JsonSerializer.Deserialize<Order>(text));
```

Cancellation isn't a failure, so `OperationCanceledException` always passes through.

## Goals

A goal says what kind of success it was. `HttpGoal` has `Created` (201), `Accepted` (202) and `NoContent` (204).

```csharp
return Success(HttpGoal.WasAccepted());
```

## Errors

Each error has a message, a severity and the place in the code that created it.

| Error | Meaning | HTTP |
|---|---|---|
| `BadRequestError` | The request makes no sense | 400 |
| `NotFound` | There is no such thing | 404 |
| `Conflict` | Valid, but not in the current state | 409 |
| `FailedDependency` | It works, but something it depends on doesn't | 424 |
| `TooEarly` | It exists, but isn't ready yet | 425 |
| `CriticalError` | Something broke, usually an exception | 500 |
| `Unavailable` | It can't answer at all | 503 |

The HTTP column is a suggestion. The library doesn't turn errors into responses; the web application does.

**Don't send an `Error` to a client.** Its `Callsite` holds a source file path, and a `CriticalError` holds the exception.

## Causes

An error can have a `Cause`, and `Chain()` lists an error with all its causes, root cause last. `AsDependency` builds the chain:

```csharp
Outcome<Power> ReadCore() => ReadPump().AsDependency("Coolant pump").Next(StartCore);

Outcome<Speed> SetSpeed() => ReadCore().AsDependency("Warp core").Next(Accelerate);
```

When the pump doesn't answer, `SetSpeed` fails with this chain:

1. `FailedDependency`: Warp core failed: Coolant pump failed: No answer
2. `FailedDependency`: Coolant pump failed: No answer
3. `Unavailable`: No answer

`Cause` is one error leading to another. `ComplexError`, which `Combine` returns, holds several errors side by side.

## Moving from version 1

| Version 1 | Version 2 |
|---|---|
| `Resolve`, `DidSucceed`, `DidNotSucceed`, `Unpack` | `Match` or `TryGetValue` |
| `GetError()` | `Error` |
| `SuccessOutcome<T>`, `FailureOutcome<T>` | `Outcome<T>` |
| `AggregateOutcomes` | `Combine` |
| `WithOutcome`, `WithProtectedOutcome` | `Attempt`, `AttemptValue` |
| `OutcomeIsNotNull` | `IsNotNull` or `Attempt` |
| `ComplexError<T>.CollectedFailures` | `ComplexError.Errors` |
| Asynchronous `Next` caught exceptions | It doesn't; use `Attempt` |
