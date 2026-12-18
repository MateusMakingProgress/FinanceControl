using FinanceControl.Domain.Entities;
using FinanceControl.Domain.Exceptions;

namespace FinanceControl.Domain.Tests.Entities
{
    public class HouseholdTests
    {
        private static readonly Guid DefaultId = new("33333333-3333-3333-3333-333333333333");
        private static readonly Guid OtherHouseholdId = new("44444444-4444-4444-4444-444444444444");
        private static readonly Guid AnaId = new("55555555-5555-5555-5555-555555555555");
        private static readonly Guid BrunoId = new("66666666-6666-6666-6666-666666666666");

        private static Household CreateHousehold(
            Guid? id = null,
            string name = "Moreno family")
        {
            return new Household(id ?? DefaultId, name);
        }

        private static Member CreateMember(
            Guid? id = null,
            string name = "Ana",
            Guid? householdId = null)
        {
            return new Member(id ?? AnaId, name, householdId ?? DefaultId);
        }

        [Fact]
        public void Constructor_ValidData_SetsIdAndName()
        {
            var id = new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc");

            var household = CreateHousehold(id: id, name: "Lenny family");

            Assert.Equal(id, household.Id);
            Assert.Equal("Lenny family", household.Name);
        }

        [Fact]
        public void Constructor_NewHousehold_HasNoMembers()
        {
            var household = CreateHousehold();

            Assert.Empty(household.Members);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        public void Constructor_BlankName_Throws(string name)
        {
            Assert.Throws<DomainException>(() => CreateHousehold(name: name));
        }

        [Fact]
        public void Constructor_NameWithSurroundingSpaces_StoresTrimmedName()
        {
            var household = CreateHousehold(name: "     Lenny family     ");

            Assert.Equal("Lenny family", household.Name);
        }

        [Fact]
        public void Constructor_EmptyId_Throws()
        {
            Assert.Throws<DomainException>(() => CreateHousehold(id: Guid.Empty));
        }

        [Fact]
        public void AddMember_ValidMember_AddsMemberToHousehold()
        {
            var household = CreateHousehold();
            var member = CreateMember();

            household.AddMember(member);

            var added = Assert.Single(household.Members);
            Assert.Same(member, added);
        }

        [Fact]
        public void AddMember_TwoDifferentMembers_AddsBoth()
        {
            var household = CreateHousehold();
            var ana = CreateMember(id: AnaId, name: "Ana");
            var bruno = CreateMember(id: BrunoId, name: "Bruno");

            household.AddMember(ana);
            household.AddMember(bruno);

            Assert.Equal(2, household.Members.Count);
            Assert.Contains(ana, household.Members);
            Assert.Contains(bruno, household.Members);
        }

        [Fact]
        public void Members_ModifiedThroughCast_Throws()
        {
            var household = CreateHousehold();
            var members = (ICollection <Member>) household.Members;

            Assert.Throws<NotSupportedException>(() => members.Add(CreateMember()));
        }

        [Theory]
        [InlineData("Ana")]
        [InlineData("ANA")]
        [InlineData("   ana    ")]
        public void AddMember_NameAlreadyUsedIgnoringCase_Throws(string name)
        {
            var household = CreateHousehold();
            household.AddMember(CreateMember(id: AnaId, name: "Ana"));
            var duplicate = CreateMember(id: BrunoId, name: name);

            Assert.Throws<DomainException>(() => household.AddMember(duplicate));
        }

        [Fact]
        public void AddMember_IdAlreadyInHousehold_Throws()
        {
            var household = CreateHousehold();
            household.AddMember(CreateMember(id: AnaId, name: "Ana"));
            var sameId = CreateMember(id: AnaId, name: "Bruno");

            Assert.Throws<DomainException>(() => household.AddMember(sameId));
        }

        [Fact]
        public void AddMember_MemberOfAnotherHousehold_Throws()
        {
            var household = CreateHousehold();
            var foreignMember = CreateMember(householdId: OtherHouseholdId);

            Assert.Throws<DomainException>(() => household.AddMember(foreignMember));
        }

        [Fact]
        public void AddMember_Null_ThrowsArgumentNullException()
        {
            var household = CreateHousehold();

            Assert.Throws<ArgumentNullException>(() => household.AddMember(null!));
        }

        [Fact]
        public void AddMember_NameAlreadyUsed_MessageContainsTheName()
        {
            var household = CreateHousehold();
            household.AddMember(CreateMember(id: AnaId, name: "Ana"));
            var duplicate = CreateMember(id: BrunoId, name: "ANA");

            var exception = Assert.Throws<DomainException>(() => household.AddMember(duplicate));

            Assert.Contains("ANA", exception.Message);
        }
    }
}
