using System;
using System.Collections.Generic;
using System.Text;

namespace FinanceControl.Domain.ValueObjects
{
    public sealed record Deduction(string Name, Money Amount);
}
