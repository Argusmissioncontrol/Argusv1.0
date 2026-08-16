using Argus.Core.Cognition.Communication;

namespace Argus.Core.Tests.Cognition.Communication;

public sealed class LocationMemoryExpressionTests
{
    private readonly LocationMemoryExpression _expression =
        new();


    [Fact]
    public void NewBody_WithLabel_NamesExactResolvedTarget()
    {
        string result =
            _expression.Express(
                systemAddress:
                    111,
                bodyId:
                    9,
                label:
                    " Selected Body ",
                created:
                    true);


        Assert.Equal(
            "Got it. I've pinned Selected Body.",
            result);
    }


    [Fact]
    public void DuplicateBody_DoesNotClaimNewMemory()
    {
        string result =
            _expression.Express(
                systemAddress:
                    111,
                bodyId:
                    9,
                label:
                    "Selected Body",
                created:
                    false);


        Assert.Equal(
            "Selected Body is already pinned.",
            result);
    }


    [Fact]
    public void BodyWithoutLabel_UsesStableIdentity()
    {
        string result =
            _expression.Express(
                systemAddress:
                    111,
                bodyId:
                    9,
                label:
                    null,
                created:
                    true);


        Assert.Equal(
            "Got it. I've pinned body 9 in system 111.",
            result);
    }


    [Fact]
    public void SystemWithoutLabel_UsesStableIdentity()
    {
        string result =
            _expression.Express(
                systemAddress:
                    111,
                bodyId:
                    null,
                label:
                    null,
                created:
                    true);


        Assert.Equal(
            "Got it. I've pinned system 111.",
            result);
    }
    [Fact]
    public void ForgottenBody_WithLabel_NamesExactRemovedTarget()
    {
        string result =
            _expression.ExpressForgotten(
                systemAddress:
                    111,
                bodyId:
                    9,
                label:
                    " Selected Body ");


        Assert.Equal(
            "Removed Selected Body from your pins.",
            result);
    }


    [Fact]
    public void NoPins_ReportsEmptyPinCollection()
    {
        string result =
            _expression.ExpressNoPins();


        Assert.Equal(
            "You don't have any pinned locations.",
            result);
    }
}
