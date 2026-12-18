using FinanceControl.Domain.Common;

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
            _members.Add(member);
        }

        public Guid Id { get; }
        public string Name { get; }
        public IReadOnlyList<Member> Members => _members.AsReadOnly();
    }
}
