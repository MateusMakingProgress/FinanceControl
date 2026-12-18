using FinanceControl.Domain.Common;
using FinanceControl.Domain.Exceptions;

namespace FinanceControl.Domain.Entities
{
    public sealed class Household
    {
        private readonly List<Member> _members = [];

        public Household(Guid id, string name)
        {
            Id = Guard.NotEmpty(id, "Household id");
            Name = Guard.NotBlank(name, "Household name");
        }

        public void AddMember(Member member)
        {
            ArgumentNullException.ThrowIfNull(member);

            if (member.HouseholdId != Id)
                throw new DomainException("Member belongs to another household.");
            if (_members.Any(existing => existing.Id == member.Id))
                throw new DomainException("Member is already in this household.");
            if (_members.Any(existing => string.Equals(existing.Name, member.Name, StringComparison.OrdinalIgnoreCase)))
                throw new DomainException($"A member named '{member.Name}' already exists in this household.");

            _members.Add(member);
        }

        public Guid Id { get; }
        public string Name { get; }
        public IReadOnlyList<Member> Members => _members.AsReadOnly();
    }
}
