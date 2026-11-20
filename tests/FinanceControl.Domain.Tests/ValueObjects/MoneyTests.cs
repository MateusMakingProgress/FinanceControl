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
}