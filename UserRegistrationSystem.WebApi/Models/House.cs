namespace UserRegistrationSystem.WebApi.Models
{
    public class House
    {
        public int Id { get; set; }

        public int RoomCount { get; set; }

        public bool HasGarage { get; set; }

        public int UserId { get; set; }

        public User User { get; set; }
    }
}
