using HotelBookingSystem.Models.Entities;

namespace HotelBookingSystem.Models.Dtos
{
    public class CreateRoomResponseDto
    {
        public int StatusCode { get; set; }

        public string Message { get; set; }

        public int RoomId { get; set; }

        public int HotelId { get; set; }

        public string RoomNumber { get; set; }

        public RoomType RoomType { get; set; }

        public decimal PricePerNight { get; set; }

        public int Capacity { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; }
    }
}