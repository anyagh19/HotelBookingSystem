namespace HotelBookingSystem.Models.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int? HotelId { get; set; }
        public Role role { get; set; } = Role.User;

    }

    public enum Role
    {
        Admin,
        User
    }
}