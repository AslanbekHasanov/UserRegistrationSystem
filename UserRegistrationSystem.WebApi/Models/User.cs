using System.Net;
using System.Runtime.ConstrainedExecution;

namespace UserRegistrationSystem.WebApi.Models
{
    public class User
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public int Age { get; set; }

        public string PhoneNumber { get; set; }

        public Address Address { get; set; }

        public House House { get; set; }

        public List<Car> Cars { get; set; }

        public List<FamilyMember> FamilyMembers { get; set; }
    }
}
