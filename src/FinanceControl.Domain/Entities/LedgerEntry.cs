using FinanceControl.Domain.Exceptions;
using FinanceControl.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinanceControl.Domain.Entities
{
    public abstract class LedgerEntry
    {
        protected LedgerEntry(DateOnly date, string? description)
        {
            Date = date;
            Description = string.IsNullOrWhiteSpace(description) ? null : description;
        }

        public DateOnly Date { get; }

        public string? Description { get; }

        protected static void VerifyPositiveValue(Money value, string valueName)
        {
            if (!value.IsPositive)
                throw new DomainException(valueName + " must be greater than zero.");
        }
    }
}
