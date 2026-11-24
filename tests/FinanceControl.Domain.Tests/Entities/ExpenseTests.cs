using FinanceControl.Domain.Entities;
using FinanceControl.Domain.Enums;
using FinanceControl.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinanceControl.Domain.Tests.Entities
{
    public class ExpenseTests
    {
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
    }
}
