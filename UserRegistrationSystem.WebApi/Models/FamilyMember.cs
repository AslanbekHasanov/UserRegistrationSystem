namespace UserRegistrationSystem.WebApi.Models
{
    public class FamilyMember
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public string Relation { get; set; }

        public int Age { get; set; }

        public int UserId { get; set; }

        public User User { get; set; }
    }
}
