using System.Text.Json;
using Library.Operations.Errors;
using Library.Operations.Extensions;
using Library.Operations.Indicators;
using Library.Operations.Outcomes;
using static Library.Operations.Functions.Outcomes;

namespace Library.Operations.Tests;

public class DependencyTests
{
    [Fact]
    public void AsDependency_Failure_KeepsTheOriginalErrorAsCause()
    {
        var offline = new Unavailable("No answer");

        var outcome = Failure<int>(offline).AsDependency("Warp core");

        var error = Assert.IsType<FailedDependency>(outcome.Error);
        Assert.Equal("Warp core", error.Dependency);
        Assert.Equal("Warp core failed: No answer", error.Message);
        Assert.Same(offline, error.Cause);
    }

    [Fact]
    public void AsDependency_Failure_KeepsSeverityAndPointsAtTheCaller()
    {
        var outcome = Failure<int>(new TooEarly("Starting")).AsDependency("Warp core");

        Assert.Equal(Severity.Warning, outcome.Error!.Severity);
        Assert.Equal(nameof(AsDependency_Failure_KeepsSeverityAndPointsAtTheCaller), outcome.Error.Callsite.Caller);
    }

    [Fact]
    public void AsDependency_Success_PassesThrough()
    {
        var outcome = Success(5);

        Assert.Same(outcome, outcome.AsDependency("Warp core"));
    }

    [Fact]
    public void Chain_NestedDependencies_EndsAtTheRootCause()
    {
        var root = new Unavailable("No answer");

        var outcome = Failure<int>(root).AsDependency("Coolant pump").AsDependency("Warp core");

        var chain = outcome.Error!.Chain().ToList();
        Assert.Equal(3, chain.Count);
        Assert.Same(outcome.Error, chain[0]);
        Assert.Equal("Coolant pump", Assert.IsType<FailedDependency>(chain[1]).Dependency);
        Assert.Same(root, chain[2]);
    }

    [Fact]
    public void Chain_ErrorWithoutCause_IsJustTheError()
    {
        var error = new Conflict("Switched off");

        Assert.Same(error, Assert.Single(error.Chain()));
        Assert.Null(error.Cause);
    }

    [Fact]
    public void TapError_RunsOnlyOnFailure()
    {
        var seen = new List<Error>();
        var error = new Conflict("Switched off");

        Success(1).TapError(seen.Add);
        var failure = Failure<int>(error);

        Assert.Same(failure, failure.TapError(seen.Add));
        Assert.Same(error, Assert.Single(seen));
    }

    [Fact]
    public async Task PendingOutcome_BehavesLikeAFinishedOne()
    {
        var seen = new List<Error>();

        var outcome = await Task.FromResult(Failure<int>(new Unavailable("No answer")))
            .AsDependency("Warp core")
            .TapError(seen.Add);

        Assert.IsType<FailedDependency>(outcome.Error);
        Assert.Equal(nameof(PendingOutcome_BehavesLikeAFinishedOne), outcome.Error.Callsite.Caller);
        Assert.Same(outcome.Error, Assert.Single(seen));
    }

    [Fact]
    public void Attempt_CodeThatThrows_BecomesACriticalError()
    {
        var outcome = Attempts.Attempt(() => JsonSerializer.Deserialize<string[]>("garbled"));

        Assert.IsAssignableFrom<JsonException>(Assert.IsType<CriticalError>(outcome.Error).CaughtException);
    }

    [Fact]
    public void Attempt_CodeThatReturnsNull_BecomesIsNull()
        => Assert.IsType<IsNull<string>>(Attempts.Attempt(() => (string?)null).Error);

    [Fact]
    public void Attempt_CodeThatReturnsAValue_Succeeds()
    {
        Assert.True(Attempts.Attempt(() => "ready").TryGetValue(out var value));
        Assert.Equal("ready", value);
    }

    [Fact]
    public void Attempt_Cancellation_IsNotCaught()
        => Assert.Throws<OperationCanceledException>(
            () => Attempts.Attempt<string>(() => throw new OperationCanceledException()));
}
