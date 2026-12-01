using FinanceControl.Domain.Exceptions;
using FinanceControl.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinanceControl.Domain.Entities
{
    public sealed class Income : LedgerEntry
    {
        private readonly List<Deduction> _deductions;

        public Income(Money gross, IEnumerable<Deduction> deductions, DateOnly date, string? description = null)
            : base(date, description)
        {
            if (!gross.IsPositive)
                throw new DomainException("Gross income must be greater than zero.");

            var deductionList = deductions.ToList();
            var net = CalculateNet(gross, deductionList);

            if (net.IsNegative)
                throw new DomainException("Deductions cannot exceed the gross income.");
        
            Gross = gross;
            _deductions = deductionList;
        }

        public Money Gross { get; }
        public IReadOnlyList<Deduction> Deductions => _deductions;
        public Money Net => CalculateNet(Gross, _deductions);
        private static Money CalculateNet(Money gross, IEnumerable<Deduction> deductions) =>
            deductions.Aggregate(gross, (net, deduction) => net.Subtract(deduction.Amount));
    }
}
