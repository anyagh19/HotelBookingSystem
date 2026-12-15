
namespace HotelBookingSystem.Models.Dtos
{
    public class HotelBookingSummaryDto
    {
        public int HotelId { get; set; }

        public int TotalBookings { get; set; }

        public int PendingBookings { get; set; }

        public int ConfirmedBookings { get; set; }

        public int CancelledBookings { get; set; }

        public int CompletedBookings { get; set; }

        public decimal TotalRevenue { get; set; }
    }
}