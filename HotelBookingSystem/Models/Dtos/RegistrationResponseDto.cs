namespace HotelBookingSystem.Models.Dtos
{
    public class RegistrationResponseDto
    {
        public int UserId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string Role { get; set; }
        public int StatusCode { get; set; }

        public string Message { get; set; }
    }
}