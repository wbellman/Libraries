using Library.Operations.Errors;
using static Library.Operations.Functions.GuidFunctions;

namespace Library.Operations.Tests;

public class GuidFunctionsTests
{
    private static readonly Guid SomeId = new("5b0c3f5e-8f6e-4a43-9a1c-0d4a7f1e2b11");

    [Fact]
    public void GuidIsValid_RealId_Succeeds()
    {
        Assert.True(GuidIsValid(SomeId).TryGetValue(out var id));
        Assert.Equal(SomeId, id);
    }

    [Fact]
    public void GuidIsValid_Null_FailsWithNullGuid()
    {
        Assert.IsType<NullGuid>(GuidIsValid(null).Error);
    }

    [Fact]
    public void GuidIsValid_Empty_FailsWithEmptyGuid()
    {
        Assert.IsType<EmptyGuid>(GuidIsValid(Guid.Empty).Error);
    }

    [Fact]
    public void GuidIsNotNull_Value_Succeeds()
    {
        Assert.True(GuidIsNotNull(Guid.Empty).Succeeded);
    }

    [Fact]
    public void GuidIsNotEmpty_Empty_Fails()
    {
        Assert.True(GuidIsNotEmpty(Guid.Empty).Failed);
    }

    [Fact]
    public void OnlyValidGuids_AllValid_ReturnsThemInOrder()
    {
        var other = new Guid("c2d5f0a1-3b47-4e8e-9f60-7a1b2c3d4e5f");

        Assert.True(OnlyValidGuids([SomeId, other]).TryGetValue(out var ids));
        Assert.Equal([SomeId, other], ids);
    }

    [Fact]
    public void OnlyValidGuids_OneInvalid_FailsWithEveryProblem()
    {
        var complex = Assert.IsType<ComplexError>(OnlyValidGuids([SomeId, null, Guid.Empty]).Error);

        Assert.Collection(complex.Errors,
            error => Assert.IsType<NullGuid>(error),
            error => Assert.IsType<EmptyGuid>(error));
    }

    [Fact]
    public void OnlyValidGuids_None_FailsWithNoValidGuids()
    {
        Assert.IsType<NoValidGuids>(OnlyValidGuids([]).Error);
    }

    [Fact]
    public void GuidErrors_RecordWhereTheyWereRaised()
    {
        var callsite = new EmptyGuid().Callsite;

        Assert.Equal(nameof(GuidErrors_RecordWhereTheyWereRaised), callsite.Caller);
        Assert.EndsWith("GuidFunctionsTests.cs", callsite.Filename);
        Assert.True(callsite.LineNumber > 0);
    }
}
