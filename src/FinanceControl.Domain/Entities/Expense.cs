using FinanceControl.Domain.Enums;
using FinanceControl.Domain.Exceptions;
using FinanceControl.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinanceControl.Domain.Entities
{
    public sealed class Expense : LedgerEntry
    {
        public Expense(
            Money amount,
            DateOnly date,
            ExpenseNature nature,
            PaymentMethod paymentMethod,
            string? description = null)
            : base(date, description)
        {

            if (!amount.IsPositive)
                throw new DomainException("Expense amount must be grater than zero.");
            if (!Enum.IsDefined(nature))
                throw new DomainException("Expense nature is not valid.");
            if (!Enum.IsDefined(paymentMethod))
                throw new DomainException("Payment method is not valid.");

            Amount = amount;
            Nature = nature;
            PaymentMethod = paymentMethod;
        }

        public Money Amount { get; }
        public ExpenseNature Nature { get; }
        public PaymentMethod PaymentMethod { get; }
    }
}
