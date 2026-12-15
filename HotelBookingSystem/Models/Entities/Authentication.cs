using System.ComponentModel.DataAnnotations;

namespace HotelBookingSystem.Models.Entities
{
    public class Authentication
    {
        public int Id { get; set; }
        [Required]
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
