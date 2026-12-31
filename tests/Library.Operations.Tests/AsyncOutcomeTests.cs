using Library.Operations.Errors;
using Library.Operations.Extensions;
using Library.Operations.Outcomes;
using static Library.Operations.Functions.Outcomes;

namespace Library.Operations.Tests;

public class AsyncOutcomeTests
{
    private static readonly NotFound Missing = new("order 7");

    private static Task<Outcome<T>> Later<T>(Outcome<T> outcome)
        where T : notnull
        => Task.FromResult(outcome);

    [Fact]
    public async Task Next_AsyncStepAfterSyncOutcome_RunsIt()
    {
        var outcome = await Success(2).Next(v => Later(Success(v + 1)));

        Assert.True(outcome.TryGetValue(out var value));
        Assert.Equal(3, value);
    }

    [Fact]
    public async Task Chain_OnTask_RunsEachStepInOrder()
    {
        var outcome = await Later(Success(2))
            .Next(v => Success(v * 3))
            .Next(v => Later(Success(v + 1)))
            .Map(v => $"#{v}")
            .Ensure(text => text.Length > 1, text => new WasEmpty(text));

        Assert.True(outcome.TryGetValue(out var text));
        Assert.Equal("#7", text);
    }

    [Fact]
    public async Task Chain_OnTask_StopsAtTheFirstFailure()
    {
        var steps = 0;

        var outcome = await Later(Failure<int>(Missing))
            .Next(v =>
            {
                steps++;
                return Success(v);
            })
            .Map(v => steps++)
            .Tap(v => steps++);

        Assert.Equal(0, steps);
        Assert.Same(Missing, outcome.Error);
    }

    [Fact]
    public async Task OrElse_And_Match_OnTask()
    {
        var text = await Later(Failure<int>(Missing))
            .OrElse(error => Success(-1))
            .Match(v => $"value {v}", error => "error");

        Assert.Equal("value -1", text);
    }

    [Fact]
    public async Task Next_WithToken_PassesTheTokenToTheStep()
    {
        using var source = new CancellationTokenSource();
        CancellationToken received = default;

        await Later(Success(1)).Next((v, token) =>
        {
            received = token;
            return Later(Success(v));
        }, source.Token);

        Assert.Equal(source.Token, received);
    }

    [Fact]
    public async Task Next_WithCancelledToken_ThrowsBeforeTheStepRuns()
    {
        using var source = new CancellationTokenSource();
        await source.CancelAsync();
        var ran = false;

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Later(Success(1)).Next((v, token) =>
            {
                ran = true;
                return Later(Success(v));
            }, source.Token));

        Assert.False(ran);
    }

    [Fact]
    public async Task Next_CancellationInsideAStep_PropagatesInsteadOfBecomingAnError()
    {
        Func<int, Outcome<int>> step = v => throw new OperationCanceledException();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Later(Success(1)).Next(step));
    }

    [Fact]
    public async Task Next_ExceptionInsideAStep_PropagatesAsABug()
    {
        Func<int, Outcome<int>> step = v => throw new InvalidOperationException("bug");

        await Assert.ThrowsAsync<InvalidOperationException>(() => Later(Success(1)).Next(step));
    }

    // In v1, SoftDelete used WithProtectedOutcome here and reported success even though the update failed.
    [Fact]
    public async Task Map_AfterAFailedUpdate_StaysAFailure()
    {
        var entity = "order 7";

        var outcome = await Later(Failure<string>(new BadRequestError("update failed"))).Map(_ => entity);

        Assert.IsType<BadRequestError>(outcome.Error);
    }
}
