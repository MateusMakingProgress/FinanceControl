using System;
using System.Collections.Generic;
using System.Text;
using FinanceControl.Domain.Common;

namespace FinanceControl.Domain.Entities
{
    public sealed class Member
    {
        public Member(Guid id, string name, Guid householdId)
        {
            Id = Guard.NotEmpty(id, "Member id");
            Name = Guard.NotBlank(name, "Member name");
            HouseHoldId = Guard.NotEmpty(householdId, "Household id");
        }

        public Guid Id { get; }
        public string Name { get; }
        public Guid HouseHoldId { get; }
    }
}
