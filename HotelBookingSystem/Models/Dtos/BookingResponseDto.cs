
using HotelBookingSystem.Models.Entities;

namespace HotelBookingSystem.Models.Dtos
{
    public class BookingResponseDto
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int HotelId { get; set; }

        public string HotelName { get; set; }

        public int RoomId { get; set; }

        public string RoomNumber { get; set; }

        public RoomType RoomType { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public int NumberOfGuests { get; set; }

        public int TotalNights { get; set; }

        public decimal PricePerNight { get; set; }

        public decimal TotalAmount { get; set; }

        public bool IsPaid { get; set; }

        public BookingStatus Status { get; set; }

        public DateTime BookingDate { get; set; }
    }
}