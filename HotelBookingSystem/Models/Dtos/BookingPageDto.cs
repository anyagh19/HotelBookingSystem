
namespace HotelBookingSystem.Models.Dtos
{
    public class BookingPageDto
    {
        public int RoomId { get; set; }

        public int HotelId { get; set; }

        public string HotelName { get; set; }

        public string HotelAddress { get; set; }

        public string RoomNumber { get; set; }

        public string RoomType { get; set; }

        public decimal PricePerNight { get; set; }

        public int Capacity { get; set; }

        public string? Description { get; set; }
    }
}
