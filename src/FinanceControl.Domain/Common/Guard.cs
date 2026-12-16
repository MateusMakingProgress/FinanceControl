using FinanceControl.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinanceControl.Domain.Common
{
    internal static class Guard
    {
        public static string NotBlank(string? value, string valueName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException($"{valueName} cannot be empty or whitespace.");

            return value.Trim();
        }
    }
}
