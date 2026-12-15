using System.ComponentModel.DataAnnotations;

namespace HotelBookingSystem.Models.Dtos
{
    public class UpdateHotelDto
    {
        [Required]
        [StringLength(150)]
        public string Name { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        [StringLength(100)]
        public string City { get; set; }

        [Required]
        [StringLength(100)]
        public string Country { get; set; }

        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string? Website { get; set; }

        [Required]
        [Range(1, 10000)]
        public int NumberOfRooms { get; set; }
    }
}