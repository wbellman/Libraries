using Library.Operations.Errors;
using Library.Operations.Extensions;
using Library.Operations.Goals;
using Library.Operations.Outcomes;
using static Library.Operations.Functions.Outcomes;

namespace Library.Operations.Tests;

public class CombineAndErrorTests
{
    [Fact]
    public void Combine_AllSucceed_KeepsEveryValueInOrder()
    {
        Assert.True(new[] { Success(1), Success(2), Success(3) }.Combine().TryGetValue(out var values));
        Assert.Equal([1, 2, 3], values);
    }

    [Fact]
    public void Combine_SomeFail_ListsEveryErrorOnce()
    {
        var first = new NotFound("a");
        var second = new WasEmpty("b");

        var outcome = new[] { Success(1), Failure<int>(first), Failure<int>(second) }.Combine();

        var complex = Assert.IsType<ComplexError>(outcome.Error);
        Assert.Equal<Error>([first, second], complex.Errors);
        Assert.Contains("Detected 2 failures", complex.Message);
    }

    [Fact]
    public async Task Combine_Tasks_BehavesLikeTheSyncVersion()
    {
        Task<Outcome<int>>[] outcomes = [Task.FromResult(Success(1)), Task.FromResult(Failure<int>(new NotFound("x")))];

        var outcome = await outcomes.Combine();

        Assert.Single(Assert.IsType<ComplexError>(outcome.Error).Errors);
    }

    [Fact]
    public async Task Combine_TaskCancelled_Propagates()
    {
        Task<Outcome<int>>[] outcomes =
            [Task.FromResult(Success(1)), Task.FromCanceled<Outcome<int>>(new CancellationToken(canceled: true))];

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => outcomes.Combine());
    }

    [Fact]
    public void CriticalError_WithException_DescribesItOnce()
    {
        var error = new CriticalError("save failed", new InvalidOperationException("deadlock"));

        var text = error.ToString();

        Assert.Equal(1, CountOf("save failed", text));
        Assert.Contains("deadlock", text);
        Assert.True(error.Excepted);
    }

    [Fact]
    public void CriticalError_WithoutException_IsJustTheMessage()
    {
        var error = new CriticalError("config missing", caller: "Load", filename: "Startup.cs", lineNumber: 12);

        Assert.Equal("Critical: config missing at Load in Startup.cs:12", error.ToString());
    }

    [Fact]
    public void HttpGoal_Created_CanCarryALocation()
    {
        Assert.Equal("/orders/7", HttpGoal.WasCreated("/orders/7").Location);
        Assert.Null(HttpGoal.WasCreated().Location);
    }

    private static int CountOf(string part, string text)
        => (text.Length - text.Replace(part, "").Length) / part.Length;
}
