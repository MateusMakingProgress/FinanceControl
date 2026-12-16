using System;
using System.Collections.Generic;
using System.Text;

namespace FinanceControl.Domain.Entities
{
    public sealed class Member
    {
        public Member(Guid id, string name, Guid householdId)
        {
            Id = id;
            Name = name;
            HouseHoldId = householdId;
        }

        public Guid Id { get; }
        public string Name { get; }
        public Guid HouseHoldId { get; }
    }
}
