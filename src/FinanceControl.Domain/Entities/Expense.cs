using FinanceControl.Domain.Enums;
using FinanceControl.Domain.Exceptions;
using FinanceControl.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinanceControl.Domain.Entities
{
    public sealed class Expense
    {
        public Expense(
            Money amount,
            DateOnly date,
            ExpenseNature nature,
            PaymentMethod paymentMethod,
            string? description = null)
        {
            if (!amount.IsPositive)
                throw new DomainException("Expense amount must be grater than zero.");
            Amount = amount;
            Date = date;
            Nature = nature;
            PaymentMethod = paymentMethod;
            Description = description;
        }

        public Money Amount { get; }
        public DateOnly Date { get; }
        public ExpenseNature Nature { get; }
        public PaymentMethod PaymentMethod { get; }
        public string? Description { get; }
    }
}
