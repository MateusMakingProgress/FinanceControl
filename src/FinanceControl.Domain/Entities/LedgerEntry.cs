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
    }
}
