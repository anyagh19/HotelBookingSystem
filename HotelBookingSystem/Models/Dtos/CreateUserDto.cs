using HotelBookingSystem.Models.Entities;

namespace HotelBookingSystem.Models.Dtos
{
    public class CreateUserDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public Role role { get; set; } = Role.User;
    }
}
