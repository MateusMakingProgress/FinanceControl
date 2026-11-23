using FinanceControl.Domain.ValueObjects;
using FinanceControl.Domain.Entities;
using FinanceControl.Domain.Exceptions;

namespace FinanceControl.Domain.Tests.Entities
{
    public class IncomeTests
    {
        [Fact]
        public void Net_GroosWithDeductions_ReturnsGrossMinusDeductions()
        {
            var deductions = new[]
            {
                new Deduction("Social Security", Money.Brl(500.00m)),
                new Deduction("Income tax", Money.Brl(300.00m))
            };
            var income = new Income(Money.Brl(5000.00m), deductions);

            var net = income.Net;

            Assert.Equal(Money.Brl(4200.00m), net);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-100)]
        public void Constructor_GrossNotPositive_Throws(int grossAmount)
        {
            var gross = Money.Brl(grossAmount);

            Assert.Throws<DomainException>(() => new Income(gross, []));
        }

        [Fact]
        public void Constructor_DeductionsGreaterThanGross_Throws()
        {
            var deductions = new[]
            {
                new Deduction("Social security", Money.Brl(800.00m)),
                new Deduction("Income tax", Money.Brl(300.00m))
            };

            Assert.Throws<DomainException>(() => new Income(Money.Brl(1000.00m), deductions));
        }

        [Fact]
        public void Net_DeductionsEqualToGross_ReturnsZero()
        {
            var deductions = new[] { new Deduction("Advance payment", Money.Brl(1000.00m)) };
            var income = new Income(Money.Brl(1000.00m), deductions);

            Assert.Equal(Money.Brl(0.00m), income.Net);
        }
    }
}
