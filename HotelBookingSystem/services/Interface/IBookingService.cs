
using HotelBookingSystem.Models.Dtos;

namespace HotelBookingSystem.services.Interface
{
    public interface IBookingService
    {
        Task<BookingResponseDto> BookRoomAsync(
            CreateBookingDto dto, int userId);

        Task<List<BookingResponseDto>> GetMyBookingsAsync(
            int userId);

        Task<BookingResponseDto?> GetBookingByIdAsync(
            int bookingId);

        Task<bool> CancelBookingAsync(
            int bookingId, int userId);

        Task<List<BookingResponseDto>?> GetHotelBookingsAsync(
            int hotelId, int ownerId);

        Task<HotelBookingSummaryDto?> GetHotelBookingSummaryAsync(
            int hotelId, int ownerId);

        Task<BookingPageDto?> GetBookingPageAsync(int roomId);
        Task<bool> CheckRoomAvailabilityAsync(
    int roomId,
    DateTime checkInDate,
    DateTime checkOutDate);
    }
}