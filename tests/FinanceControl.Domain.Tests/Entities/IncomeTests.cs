using FinanceControl.Domain.ValueObjects;
using FinanceControl.Domain.Entities;
using FinanceControl.Domain.Exceptions;

namespace FinanceControl.Domain.Tests.Entities
{
    public class IncomeTests
    {
        private static Income CreateIncome(
            decimal gross = 1000,
            IEnumerable<Deduction>? deductions = null,
            DateOnly? date = null,
            string? description = null)
        {
            return new Income(Money.Brl(gross), deductions ?? [], date ?? new DateOnly(2026, 11, 20), description);
        }

        [Fact]
        public void Net_GrossWithDeductions_ReturnsGrossMinusDeductions()
        {
            var deductions = new[]
            {
                new Deduction("Social Security", Money.Brl(500.00m)),
                new Deduction("Income tax", Money.Brl(300.00m))
            };

            var income = CreateIncome(5000.00m, deductions);

            var net = income.Net;

            Assert.Equal(Money.Brl(4200.00m), net);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-100)]
        public void Constructor_GrossNotPositive_Throws(int gross)
        {
            Assert.Throws<DomainException>(() => CreateIncome(gross));
        }

        [Fact]
        public void Constructor_DeductionsGreaterThanGross_Throws()
        {
            var deductions = new[]
            {
                new Deduction("Social security", Money.Brl(800.00m)),
                new Deduction("Income tax", Money.Brl(300.00m))
            };

            Assert.Throws<DomainException>(() => CreateIncome(1000.00m, deductions));
        }

        [Fact]
        public void Net_DeductionsEqualToGross_ReturnsZero()
        {
            var deductions = new[] { new Deduction("Advance payment", Money.Brl(1000.00m)) };
            var income = CreateIncome(1000.00m, deductions);

            Assert.Equal(Money.Brl(0.00m), income.Net);
        }

        [Fact]
        public void Constructor_BlankDescription_StoresNull()
        {
            var income = CreateIncome(description: "  ");
            Assert.Null(income.Description);
        }

        [Fact]
        public void Constructor_ValidDate_SetDateProperty()
        {
            var date = new DateOnly(2026, 12, 02);
            var income = CreateIncome(date: date);
            Assert.Equal(date, income.Date);
        }

        [Fact]
        public void Constructor_ValidDescription_SetDescriptionProperty()
        {
            var description = "Market";
            var income = CreateIncome(description: description);
            Assert.Equal(description, income.Description);
        }
    }
}
