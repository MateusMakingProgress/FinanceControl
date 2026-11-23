using FinanceControl.Domain.ValueObjects;
using FinanceControl.Domain.Entities;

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
    }
}
