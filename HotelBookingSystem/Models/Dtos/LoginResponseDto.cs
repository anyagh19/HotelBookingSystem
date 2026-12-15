namespace HotelBookingSystem.Models.Dtos
{
    public class LoginResponseDto
    {
        public int statusCode { get; set; }
        public string message { get; set; }
        public string? accessToken { get; set; }
        public string? refreshToken { get; set; }
    }

}
