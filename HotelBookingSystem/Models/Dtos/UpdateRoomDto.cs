using HotelBookingSystem.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace HotelBookingSystem.Models.Dtos
{
    public class UpdateRoomDto
    {
        [Required]
        public string RoomNumber { get; set; }

        [Required]
        public RoomType RoomType { get; set; }

        [Range(1, 1000000)]
        public decimal PricePerNight { get; set; }

        [Range(1, 20)]
        public int Capacity { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; }
    }
}