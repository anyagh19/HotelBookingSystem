using HotelBookingSystem.Models.Entities;

namespace HotelBookingSystem.Models.Dtos
{
    public class RoomDetailsDto
    {
        public int Id { get; set; }

        public int HotelId { get; set; }

        public string RoomNumber { get; set; }

        public RoomType RoomType { get; set; }

        public decimal PricePerNight { get; set; }

        public int Capacity { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; }
    }
}