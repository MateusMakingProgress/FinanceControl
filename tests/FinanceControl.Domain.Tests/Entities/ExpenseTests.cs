using FinanceControl.Domain.Entities;
using FinanceControl.Domain.Enums;
using FinanceControl.Domain.Exceptions;
using FinanceControl.Domain.ValueObjects;

namespace FinanceControl.Domain.Tests.Entities
{
    public class ExpenseTests
    {
        private static Expense CreateExpense(
            decimal amount = 1000,
            DateOnly? date = null,
            ExpenseNature nature = ExpenseNature.Fixed,
            PaymentMethod paymentMethod = PaymentMethod.Cash,
            string? description = null)
        {
            return new Expense(Money.Brl(amount), date ?? new DateOnly(2026, 09, 25), nature, paymentMethod, description);
        }
        [Fact]
        public void Constructor_ValidData_SetsAllProperties()
        {
            var amount = Money.Brl(45.90m);
            var date = new DateOnly(2026, 11, 20);

            var expense = new Expense(
                amount, date, ExpenseNature.Unexpected, PaymentMethod.Pix, "Pharmacy");

            Assert.Equal(amount, expense.Amount);
            Assert.Equal(date, expense.Date);
            Assert.Equal(ExpenseNature.Unexpected, expense.Nature);
            Assert.Equal(PaymentMethod.Pix, expense.PaymentMethod);
            Assert.Equal("Pharmacy", expense.Description);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-50)]
        public void Constructor_AmountNotPositive_Throws(int amount)
        {
            var money = Money.Brl(amount);

            Assert.Throws<DomainException>(() =>
            new Expense(money, new DateOnly(2026, 11, 20), ExpenseNature.Fixed, PaymentMethod.Cash));
        }

        [Fact]
        public void Constructor_InvalidNature_Throws()
        {
            Assert.Throws<DomainException>(() =>
                new Expense(Money.Brl(10m), new DateOnly(2026, 11, 20), ExpenseNature.Fixed, (PaymentMethod)99));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public void Constructor_BlankDescription_StoresNull(string? description)
        {
            var expense = new Expense(
                Money.Brl(10m), new DateOnly(2026, 11, 20),
                ExpenseNature.Variable, PaymentMethod.Debit, description);

            Assert.Null(expense.Description);
        }
    }
}
