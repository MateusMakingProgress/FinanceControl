using FinanceControl.Domain.ValueObjects;
namespace FinanceControl.Domain.Tests.ValueObjects;
public class MoneyTests
{
    [Fact]
    public void Add_TwoAmounts_ReturnsSum()
    {
        var ten = Money.Brl(10.00m);
        var fiveFifty = Money.Brl(5.50m);

        var result = ten.Add(fiveFifty);

        Assert.Equal(Money.Brl(15.50m), result);
    }

    [Fact]
    public void Brl_HalfCent_RoundsUp()
    {
        var money = Money.Brl(0.005m);

        Assert.Equal(0.01m, money.Amount);
    }

    [Fact]
    public void Brl_LessThanHalfCent_RoundsDown()
    {
        var money = Money.Brl(0.004m);

        Assert.Equal(0.00m, money.Amount);
    }

    [Fact]
    public void Allocate_HundredIntoThree_PutsRemainingCentInLastPart()
    {
        var total = Money.Brl(100.00m);

        var parts = total.Allocate(3);

        Assert.Equal(
            new[] { Money.Brl(33.33m), Money.Brl(33.33m), Money.Brl(33.34m) },
            parts);
    }

    [Fact]
    public void Allocate_OneCentIntoThree_KeepsTheCentInLastPart()
    {
        var parts = Money.Brl(0.01m).Allocate(3);

        Assert.Equal(
            new[] { Money.Brl(0.00m), Money.Brl(0.00m), Money.Brl(0.01m) },
            parts);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Allocate_LessThanOnePart_Throws(int numberOfParts)
    {
        var total = Money.Brl(100.00m);

        Assert.Throws<ArgumentOutOfRangeException>(() => total.Allocate(numberOfParts));
    }

    [Fact]
    public void Allocate_HundredIntoSeven_PutsRemainingCentsInLastPart()
    {
        var total = Money.Brl(100.00m);
        var parts = total.Allocate(7);
        Assert.Equal(
            new[] { Money.Brl(14.28m), Money.Brl(14.28m), Money.Brl(14.28m), Money.Brl(14.28m), Money.Brl(14.28m), Money.Brl(14.28m), Money.Brl(14.32m)},
            parts);
    }

    [Fact]
    public void Allocate_HundredIntoSeven_PartsSumToTotal()
    {
        var total = Money.Brl(100.00m);

        var parts = total.Allocate(7);

        var sum = parts.Aggregate(Money.Brl(0.00m), (acc, part) => acc.Add(part));
        Assert.Equal(total, sum);
    }

    [Fact]
    public void Subtract_TwoAmounts_ReturnsDifference()
    {
        var expected = Money.Brl(10.00m);
        var fifteenFiftyCent = Money.Brl(15.50m);
        var fiveFiftyCent = Money.Brl(5.50m);

        var result = fifteenFiftyCent.Subtract(fiveFiftyCent);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(10, true)]
    [InlineData(0, false)]
    [InlineData(-10, false)]
    public void IsPositive_ReturnsExpected(int amount, bool expected)
    {
        var money = Money.Brl(amount);

        Assert.Equal(expected, money.IsPositive);
    }

    [Fact]
    public void IsPositive_AmountThatRoundsToZero_ReturnsFalse()
    {
        var money = Money.Brl(0.004m);

        Assert.False(money.IsPositive);
    }

    [Theory]
    [InlineData(-10, true)]
    [InlineData(0, false)]
    [InlineData(10, false)]
    public void IsNegative_ReturnsExpected(int amount, bool expected)
    {
        var money = Money.Brl(amount);

        Assert.Equal(expected, money.IsNegative);
    }
}