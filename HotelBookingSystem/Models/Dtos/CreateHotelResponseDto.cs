
namespace HotelBookingSystem.Models.Dtos
{
    public class CreateHotelResponseDto
    {
        public int StatusCode { get; set; }

        public string Message { get; set; }

        public int HotelId { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public string Country { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public string? Website { get; set; }

        public int NumberOfRooms { get; set; }
    }
}
