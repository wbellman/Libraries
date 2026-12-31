using Library.Operations.Errors;
using Library.Operations.Outcomes;
using static Library.Operations.Functions.Outcomes;

namespace Library.Operations.Tests;

public class OutcomeTests
{
    private static readonly NotFound Missing = new("order 7");

    [Fact]
    public void Success_HoldsTheValueAndNoError()
    {
        var outcome = Success("ready");

        Assert.True(outcome.Succeeded);
        Assert.Null(outcome.Error);
        Assert.True(outcome.TryGetValue(out var value));
        Assert.Equal("ready", value);
    }

    [Fact]
    public void Success_WithNull_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => Outcome<string>.Success(null!));
    }

    [Fact]
    public void Failure_HoldsTheErrorAndNoValue()
    {
        var outcome = Failure<string>(Missing);

        Assert.True(outcome.Failed);
        Assert.Same(Missing, outcome.Error);
        Assert.False(outcome.TryGetValue(out _));
    }

    [Fact]
    public void IsNotNull_ReferenceNull_FailsWithIsNull()
    {
        string? nothing = null;

        Assert.IsType<IsNull<string>>(IsNotNull(nothing).Error);
    }

    [Fact]
    public void IsNotNull_ValueTypeWithValue_Succeeds()
    {
        int? count = 3;

        Assert.True(IsNotNull(count).TryGetValue(out var value));
        Assert.Equal(3, value);
    }

    [Fact]
    public void IsNotNull_ValueTypeNull_FailsWithIsNull()
    {
        int? count = null;

        Assert.IsType<IsNull<int>>(IsNotNull(count).Error);
    }

    [Fact]
    public void Match_PicksTheBranchForTheOutcome()
    {
        Assert.Equal("value 2", Success(2).Match(v => $"value {v}", e => "error"));
        Assert.Equal("error", Failure<int>(Missing).Match(v => $"value {v}", e => "error"));
    }

    [Fact]
    public void Next_Success_RunsTheStep()
    {
        Assert.True(Success(2).Next(v => Success(v * 10)).TryGetValue(out var value));
        Assert.Equal(20, value);
    }

    [Fact]
    public void Next_Failure_SkipsTheStepAndKeepsTheError()
    {
        var ran = false;

        var outcome = Failure<int>(Missing).Next(v =>
        {
            ran = true;
            return Success(v);
        });

        Assert.False(ran);
        Assert.Same(Missing, outcome.Error);
    }

    [Fact]
    public void Map_TransformsTheValue()
    {
        Assert.True(Success(4).Map(v => v.ToString()).TryGetValue(out var text));
        Assert.Equal("4", text);
    }

    [Fact]
    public void Map_Failure_KeepsTheError()
    {
        Assert.Same(Missing, Failure<int>(Missing).Map(v => v + 1).Error);
    }

    [Fact]
    public void Ensure_RuleHolds_KeepsTheSuccess()
    {
        Assert.True(Success(5).Ensure(v => v > 0, v => new WasEmpty("count")).Succeeded);
    }

    [Fact]
    public void Ensure_RuleBroken_FailsWithTheGivenError()
    {
        var outcome = Success(0).Ensure(v => v > 0, v => new WasEmpty($"count {v}"));

        Assert.Equal("Was Empty: count 0", outcome.Error!.Message);
    }

    [Fact]
    public void Tap_RunsOnlyOnSuccessAndPassesTheOutcomeThrough()
    {
        var seen = new List<int>();
        var success = Success(1);

        Assert.Same(success, success.Tap(seen.Add));
        Failure<int>(Missing).Tap(seen.Add);

        Assert.Equal([1], seen);
    }

    [Fact]
    public void OrElse_RecoversAFailure()
    {
        Assert.True(Failure<int>(Missing).OrElse(error => Success(0)).TryGetValue(out var value));
        Assert.Equal(0, value);
    }

    [Fact]
    public void OrElse_Success_PassesThrough()
    {
        var success = Success(9);

        Assert.Same(success, success.OrElse(error => Success(0)));
    }

    [Fact]
    public void StubAs_FailsWithStubMethodNamingTheCaller()
    {
        var error = Assert.IsType<StubMethod>(StubAs<int>().Error);

        Assert.Contains(nameof(StubAs_FailsWithStubMethodNamingTheCaller), error.Message);
    }
}
