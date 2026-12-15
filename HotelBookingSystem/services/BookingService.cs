
using HotelBookingSystem.data;
using HotelBookingSystem.Models.Dtos;
using HotelBookingSystem.Models.Entities;
using HotelBookingSystem.services.Interface;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace HotelBookingSystem.services
{
    public class BookingService : IBookingService
    {
        private readonly ApplicationDbContext _context;

        public BookingService(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<BookingResponseDto> BookRoomAsync(
            CreateBookingDto dto, int userId)
        {
            if (dto.CheckInDate.Date < DateTime.UtcNow.Date)
                throw new InvalidOperationException(
                    "Check-in date cannot be in the past.");

            if (dto.CheckOutDate.Date <= dto.CheckInDate.Date)
                throw new InvalidOperationException(
                    "Check-out date must be after check-in date.");

            if (dto.NumberOfGuests <= 0)
                throw new InvalidOperationException(
                    "Number of guests must be at least one.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var room = await _context.Rooms
                .Include(r => r.Hotel)
                .FirstOrDefaultAsync(r => r.Id == dto.RoomId);

            if (room == null)
                throw new InvalidOperationException(
                    "Room not found.");

            if (!room.IsActive)
                throw new InvalidOperationException(
                    "This room is currently inactive.");

            if (dto.NumberOfGuests > room.Capacity)
                throw new InvalidOperationException(
                    "Number of guests exceeds room capacity.");

            var alreadyBooked = await _context.Bookings.AnyAsync(b =>
                b.RoomId == dto.RoomId &&
                (b.Status == BookingStatus.Pending ||
                 b.Status == BookingStatus.Confirmed) &&
                dto.CheckInDate.Date < b.CheckOutDate &&
                dto.CheckOutDate.Date > b.CheckInDate
            );

            if (alreadyBooked)
                throw new InvalidOperationException(
                    "This room is already booked for the selected dates.");

            int totalNights =
                (dto.CheckOutDate.Date - dto.CheckInDate.Date).Days;

            decimal totalAmount =
                room.PricePerNight * totalNights;

            var booking = new Booking
            {
                UserId = userId,
                HotelId = room.HotelId,
                RoomId = room.Id,
                CheckInDate = dto.CheckInDate.Date,
                CheckOutDate = dto.CheckOutDate.Date,
                NumberOfGuests = dto.NumberOfGuests,
                TotalAmount = totalAmount,
                IsPaid = false,
                Status = BookingStatus.Pending,
                BookingDate = DateTime.UtcNow
            };

            _context.Bookings.Add(booking);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return MapBooking(booking, room);
        }

        public async Task<List<BookingResponseDto>> GetMyBookingsAsync(
            int userId)
        {
            var bookings = await _context.Bookings
                .Include(b => b.Hotel)
                .Include(b => b.Room)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            return bookings.Select(b => MapBooking(b, b.Room)).ToList();
        }

    
        public async Task<BookingResponseDto?> GetBookingByIdAsync(
            int bookingId)
        {
            var booking = await _context.Bookings
                .Include(b => b.Hotel)
                .Include(b => b.Room)
                .FirstOrDefaultAsync(b => b.Id == bookingId);

            if (booking == null)
                return null;

            return MapBooking(booking, booking.Room);
        }

        public async Task<bool> CancelBookingAsync(
            int bookingId, int userId)
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b =>
                    b.Id == bookingId &&
                    b.UserId == userId);

            if (booking == null)
                return false;

            if (booking.Status != BookingStatus.Pending &&
                booking.Status != BookingStatus.Confirmed)
                return false;

            booking.Status = BookingStatus.Cancelled;

            await _context.SaveChangesAsync();

            return true;
        }

      
        public async Task<List<BookingResponseDto>?> GetHotelBookingsAsync(
            int hotelId, int ownerId)
        {
            var hotelExists = await _context.Hotels.AnyAsync(h =>
                h.Id == hotelId && h.OwnerId == ownerId);

            if (!hotelExists)
                return null;

            var bookings = await _context.Bookings
                .Include(b => b.Hotel)
                .Include(b => b.Room)
                .Where(b => b.HotelId == hotelId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            return bookings.Select(b => MapBooking(b, b.Room)).ToList();
        }

        public async Task<HotelBookingSummaryDto?> GetHotelBookingSummaryAsync(
            int hotelId, int ownerId)
        {
            var hotelExists = await _context.Hotels.AnyAsync(h =>
                h.Id == hotelId && h.OwnerId == ownerId);

            if (!hotelExists)
                return null;

            var bookings = await _context.Bookings
                .Where(b => b.HotelId == hotelId)
                .ToListAsync();

            return new HotelBookingSummaryDto
            {
                HotelId = hotelId,
                TotalBookings = bookings.Count,

                PendingBookings = bookings.Count(b =>
                    b.Status == BookingStatus.Pending),

                ConfirmedBookings = bookings.Count(b =>
                    b.Status == BookingStatus.Confirmed),

                CancelledBookings = bookings.Count(b =>
                    b.Status == BookingStatus.Cancelled),

                CompletedBookings = bookings.Count(b =>
                    b.Status == BookingStatus.Completed),

                TotalRevenue = bookings
                    .Where(b => b.IsPaid)
                    .Sum(b => b.TotalAmount)
            };
        }

        
        private static BookingResponseDto MapBooking(
            Booking booking, Room room)
        {
            return new BookingResponseDto
            {
                Id = booking.Id,
                UserId = booking.UserId,
                HotelId = booking.HotelId,
                HotelName = booking.Hotel.Name,
                RoomId = booking.RoomId,
                RoomNumber = room.RoomNumber,
                RoomType = room.RoomType,
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                NumberOfGuests = booking.NumberOfGuests,
                TotalNights = (
                    booking.CheckOutDate.Date -
                    booking.CheckInDate.Date).Days,
                PricePerNight = room.PricePerNight,
                TotalAmount = booking.TotalAmount,
                IsPaid = booking.IsPaid,
                Status = booking.Status,
                BookingDate = booking.BookingDate
            };
        }

        public async Task<BookingPageDto?> GetBookingPageAsync(int roomId)
        {
            return await _context.Rooms
                .Where(r => r.Id == roomId && r.IsActive)
                .Select(r => new BookingPageDto
                {
                    RoomId = r.Id,
                    HotelId = r.HotelId,
                    HotelName = r.Hotel.Name,
                    HotelAddress = r.Hotel.Address,
                    RoomNumber = r.RoomNumber,
                    RoomType = r.RoomType.ToString(),
                    PricePerNight = r.PricePerNight,
                    Capacity = r.Capacity,
                    Description = r.Description
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> CheckRoomAvailabilityAsync(
    int roomId,
    DateTime checkInDate,
    DateTime checkOutDate)
        {
            if (checkInDate.Date < DateTime.UtcNow.Date)
                throw new InvalidOperationException(
                    "Check-in date cannot be in the past.");

            if (checkOutDate.Date <= checkInDate.Date)
                throw new InvalidOperationException(
                    "Check-out date must be after check-in date.");

            var room = await _context.Rooms
                .FirstOrDefaultAsync(r =>
                    r.Id == roomId && r.IsActive);

            if (room == null)
                throw new InvalidOperationException(
                    "Room not found or inactive.");

            var alreadyBooked = await _context.Bookings.AnyAsync(b =>
                b.RoomId == roomId &&
                (b.Status == BookingStatus.Pending ||
                 b.Status == BookingStatus.Confirmed) &&
                checkInDate.Date < b.CheckOutDate &&
                checkOutDate.Date > b.CheckInDate
            );

            return !alreadyBooked;
        }
    }
}