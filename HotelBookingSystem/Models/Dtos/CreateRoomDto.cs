using System.ComponentModel.DataAnnotations;
using HotelBookingSystem.Models.Entities;

namespace HotelBookingSystem.Models.Dtos
{
    public class CreateRoomDto
    {
        [Required]
        public int HotelId { get; set; }

        [Required]
        [StringLength(20)]
        public string RoomNumber { get; set; }

        [Required]
        public RoomType RoomType { get; set; }

        [Required]
        [Range(typeof(decimal), "1", "1000000")]
        public decimal PricePerNight { get; set; }

        [Required]
        [Range(1, 20)]
        public int Capacity { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}