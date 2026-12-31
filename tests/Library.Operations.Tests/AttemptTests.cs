using Library.Operations.Errors;
using Library.Operations.Extensions;
using Library.Operations.Indicators;

namespace Library.Operations.Tests;

public class AttemptTests
{
    private static readonly CancellationToken Cancelled = new(canceled: true);

    [Fact]
    public async Task Attempt_Result_Succeeds()
    {
        var outcome = await Task.FromResult<string?>("row").Attempt();

        Assert.True(outcome.TryGetValue(out var value));
        Assert.Equal("row", value);
    }

    [Fact]
    public async Task Attempt_NullResult_FailsWithIsNull()
    {
        var outcome = await Task.FromResult<string?>(null).Attempt();

        Assert.IsType<IsNull<string>>(outcome.Error);
    }

    [Fact]
    public async Task Attempt_Exception_BecomesACriticalErrorCarryingIt()
    {
        var thrown = new InvalidOperationException("database down");

        var outcome = await Task.FromException<string?>(thrown).Attempt();

        var error = Assert.IsType<CriticalError>(outcome.Error);
        Assert.Same(thrown, error.CaughtException);
        Assert.Equal(Severity.Critical, error.Severity);
        Assert.Equal(nameof(Attempt_Exception_BecomesACriticalErrorCarryingIt), error.Callsite.Caller);
    }

    [Fact]
    public async Task Attempt_Cancellation_Propagates()
    {
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Task.FromCanceled<string?>(Cancelled).Attempt());
    }

    [Fact]
    public async Task AttemptValue_Result_Succeeds()
    {
        Assert.True((await Task.FromResult(42).AttemptValue()).TryGetValue(out var value));
        Assert.Equal(42, value);
    }

    [Fact]
    public async Task AttemptValue_Cancellation_Propagates()
    {
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Task.FromCanceled<int>(Cancelled).AttemptValue());
    }

    [Fact]
    public async Task Attempt_PlainTask_SucceedsWithTheGivenResult()
    {
        Assert.True((await Task.CompletedTask.Attempt("saved")).TryGetValue(out var value));
        Assert.Equal("saved", value);
    }

    [Fact]
    public async Task Attempt_PlainTaskThrows_BecomesACriticalError()
    {
        var outcome = await Task.FromException(new IOException("disk full")).Attempt("saved");

        Assert.IsType<IOException>(Assert.IsType<CriticalError>(outcome.Error).CaughtException);
    }

    [Fact]
    public async Task Attempt_PlainTaskCancelled_Propagates()
    {
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Task.FromCanceled(Cancelled).Attempt("saved"));
    }
}
