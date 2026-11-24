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
            if (amount.IsNegative)
                throw new DomainException("Deduction amount cannot be negative.");

            if(string.IsNullOrWhiteSpace(name))
                throw new DomainException("Deduction name cannot be empty or whitespace.");

            Name = name;
            Amount = amount;
        }

        public string Name { get; }
        public Money Amount { get; }
    }
}
