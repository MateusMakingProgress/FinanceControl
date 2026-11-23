using FinanceControl.Domain.Exceptions;
using FinanceControl.Domain.ValueObjects;

namespace FinanceControl.Domain.Tests.ValueObjects
{
    public class DeductionsTests
    {
        [Fact]
        public void Constructor_NegativeAmount_Throws()
        {
            Assert.Throws<DomainException>(() => new Deduction("Income tax", Money.Brl(-500.00m)));
        }
    }
}
