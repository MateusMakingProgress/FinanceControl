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
            if (!Enum.IsDefined(nature))
                throw new DomainException("Expense nature is not valid.");
            if (!Enum.IsDefined(paymentMethod))
                throw new DomainException("Payment method is not valid.");

            Amount = amount;
            Date = date;
            Nature = nature;
            PaymentMethod = paymentMethod;
            Description = string.IsNullOrWhiteSpace(description) ? null : description;
        }

        public Money Amount { get; }
        public DateOnly Date { get; }
        public ExpenseNature Nature { get; }
        public PaymentMethod PaymentMethod { get; }
        public string? Description { get; }
    }
}
