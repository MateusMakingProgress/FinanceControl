using System;
using System.Collections.Generic;
using System.Text;

namespace FinanceControl.Domain.Exceptions
{
    public sealed class DomainException(string message) : Exception(message);
}
