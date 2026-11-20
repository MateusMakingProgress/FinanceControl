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
}