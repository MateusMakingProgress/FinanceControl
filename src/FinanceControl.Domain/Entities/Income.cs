using FinanceControl.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinanceControl.Domain.Entities
{
    public sealed class Income
    {
        private readonly List<Deduction> _deductions;

        public Income(Money gross, IEnumerable<Deduction> deductions)
        {
            Gross = gross;
            _deductions = deductions.ToList();
        }

        public Money Gross { get; }

        public IReadOnlyList<Deduction> Deductions => _deductions;

        public Money Net =>
            _deductions.Aggregate(Gross, (net, deduction) => net.Subtract(deduction.Amount));
    }
}
