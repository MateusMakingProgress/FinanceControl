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
            ExpenseNature nature = ExpenseNature.Fixed,
            PaymentMethod paymentMethod = PaymentMethod.Cash,
            DateOnly? date = null,
            string? description = null)
        {
            return new Expense(Money.Brl(amount), date ?? new DateOnly(2026, 09, 25), nature, paymentMethod, description);
        }

        [Fact]
        public void Constructor_ValidData_SetsAllProperties()
        {
            decimal amount = 1000;
            var date = new DateOnly(2026, 11, 20);

            var expense = CreateExpense(amount: amount, nature: ExpenseNature.Unexpected, paymentMethod: PaymentMethod.Pix, date: date, description: "Pharmacy");

            Assert.Equal(Money.Brl(amount), expense.Amount);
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
            Assert.Throws<DomainException>(() =>
            CreateExpense(amount: amount));
        }

        [Fact]
        public void Constructor_InvalidNature_Throws()
        {
            Assert.Throws<DomainException>(() =>
                CreateExpense(nature: default));
        }

        [Fact]
        public void Constructor_InvalidPaymentMethod_Throws()
        {
            Assert.Throws<DomainException>(() =>
                CreateExpense(paymentMethod: default));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public void Constructor_BlankDescription_StoresNull(string? description)
        {
            var expense = CreateExpense(description: description);

            Assert.Null(expense.Description);
        }
    }
}
