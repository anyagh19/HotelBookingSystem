
using HotelBookingSystem.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace HotelBookingSystem.Models.Dtos
{
    public class RegistrationDto
    {
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }


        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(8)]
        public string Password { get; set; }

        [Required]
        [Compare("Password")]
        public string ConfirmPassword { get; set; }

        public Role Role { get; set; } = Role.User;
    }
}
