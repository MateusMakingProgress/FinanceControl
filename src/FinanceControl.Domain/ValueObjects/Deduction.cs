using FinanceControl.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinanceControl.Domain.ValueObjects
{
    public sealed record Deduction
    {
        public Deduction(string name, Money amount)
        {
            if (amount.Amount < 0)
                throw new DomainException("Deduction amount cannot be negative.");

            Name = name;
            Amount = amount;
        }

        public string Name { get; }
        public Money Amount { get; }
    }
}
