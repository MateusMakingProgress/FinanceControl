using FinanceControl.Domain.Entities;
using FinanceControl.Domain.Exceptions;

namespace FinanceControl.Domain.Tests.Entities
{
    public class MemberTests
    {
        private static readonly Guid DefaultId = new("11111111-1111-1111-1111-111111111111");
        private static readonly Guid DefaultHouseHoldId = new("22222222-2222-2222-2222-222222222222");

        private static Member CreateMember(
            Guid? id = null,
            string name = "Ana",
            Guid? householdId= null)
        {
            return new Member(id ?? DefaultId, name, householdId ?? DefaultHouseHoldId);
        }

        [Fact]
        public void Constructor_ValidData_SetsAllProperties()
        {
            var id = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
            var householdId = new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

            var member = CreateMember(id: id, name: "Bruno", householdId: householdId);

            Assert.Equal(id, member.Id);
            Assert.Equal("Bruno", member.Name);
            Assert.Equal(householdId, member.HouseHoldId);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        public void Constructor_BlankName_Throws(string name)
        {
            Assert.Throws<DomainException>(() => CreateMember(name: name));
        }

        [Fact]
        public void Constructor_NameWithSurroundingSpaces_StoresTrimmedName()
        {
            var member = CreateMember(name: "    Carla    ");

            Assert.Equal("Carla", member.Name);
        }

        [Fact]
        public void Constructor_EmptyId_Throws()
        {
            Assert.Throws<DomainException>(() => CreateMember(id: Guid.Empty));
        }

        [Fact]
        public void Constructor_EmptyHouseholdId_Throws()
        {
            Assert.Throws<DomainException>(() => CreateMember(householdId: Guid.Empty));
        }
        
    }
}
