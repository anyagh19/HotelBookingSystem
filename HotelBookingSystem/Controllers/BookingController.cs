
using HotelBookingSystem.Models.Dtos;
using HotelBookingSystem.services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HotelBookingSystem.Controllers
{
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        private int GetLoggedInUserId()
        {
            return int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );
        }

   

        [HttpGet("/Booking/CreateBooking")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> CreateBooking(int roomId)
        {
            var room = await _bookingService.GetBookingPageAsync(roomId);

            if (room == null)
            {
                return NotFound("Room not found or inactive.");
            }

            return View("~/Views/Hotel/CreateBooking.cshtml", room);
        }


        [HttpPost("/Booking/CreateBooking")]
        [Authorize(Roles = "User")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBooking(CreateBookingDto dto)
        {
            if (!ModelState.IsValid)
            {
                var room = await _bookingService.GetBookingPageAsync(dto.RoomId);

                if (room == null)
                    return NotFound();

                return View("~/Views/Hotel/CreateBooking.cshtml", room);
            }

            try
            {
                int userId = GetLoggedInUserId();

                var booking = await _bookingService.BookRoomAsync(dto, userId);

                return RedirectToAction(
                    nameof(Confirmation),
                    new { id = booking.Id }
                );
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);

                var room = await _bookingService.GetBookingPageAsync(dto.RoomId);

                if (room == null)
                    return NotFound();

                return View("~/Views/Hotel/CreateBooking.cshtml", room);
            }
        }


        [HttpGet("/Booking/Confirmation/{id}")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> Confirmation(int id)
        {
            int userId = GetLoggedInUserId();

            var booking = await _bookingService.GetBookingByIdAsync(id);

            if (booking == null || booking.UserId != userId)
            {
                return NotFound();
            }

            return View("~/Views/Hotel/Confirmation.cshtml", booking);
        }


        [HttpPost("/api/Booking/BookRoom")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> BookRoom(
            [FromBody] CreateBookingDto dto)
        {
            try
            {
                int userId = GetLoggedInUserId();

                var result = await _bookingService.BookRoomAsync(
                    dto, userId);

                return Ok(new
                {
                    statusCode = 200,
                    message = "Room booked successfully.",
                    data = result
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = ex.Message
                });
            }
        }



        [HttpGet("/api/Booking/MyBookings")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> MyBookings()
        {
            int userId = GetLoggedInUserId();

            var bookings = await _bookingService.GetMyBookingsAsync(userId);

            return Ok(new
            {
                statusCode = 200,
                message = "Your bookings retrieved successfully.",
                data = bookings
            });
        }


        [HttpGet("/api/Booking/Details/{id}")]
        [Authorize]
        public async Task<IActionResult> Details(int id)
        {
            var booking = await _bookingService.GetBookingByIdAsync(id);

            if (booking == null)
            {
                return NotFound(new
                {
                    message = "Booking not found."
                });
            }

            bool isUser = User.IsInRole("User");
            bool isAdmin = User.IsInRole("Admin");

            if (isUser && booking.UserId != GetLoggedInUserId())
            {
                return Forbid();
            }

            if (!isUser && !isAdmin)
            {
                return Forbid();
            }

            return Ok(new
            {
                statusCode = 200,
                data = booking
            });
        }


        [HttpPut("/api/Booking/Cancel/{id}")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> CancelBooking(int id)
        {
            int userId = GetLoggedInUserId();

            var result = await _bookingService.CancelBookingAsync(
                id, userId);

            if (!result)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Booking not found or cannot be cancelled."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = "Booking cancelled successfully."
            });
        }

        
        [HttpGet("/api/Booking/Hotel/{hotelId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetHotelBookings(int hotelId)
        {
            int ownerId = GetLoggedInUserId();

            var bookings = await _bookingService.GetHotelBookingsAsync(
                hotelId, ownerId);

            if (bookings == null)
            {
                return NotFound(new
                {
                    message = "Hotel not found or you don't own this hotel."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = "Hotel bookings retrieved successfully.",
                totalBookings = bookings.Count,
                data = bookings
            });
        }


        [HttpGet("/api/Booking/Hotel/{hotelId}/Summary")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetHotelBookingSummary(int hotelId)
        {
            int ownerId = GetLoggedInUserId();

            var summary = await _bookingService.GetHotelBookingSummaryAsync(
                hotelId, ownerId);

            if (summary == null)
            {
                return NotFound(new
                {
                    message = "Hotel not found or you don't own this hotel."
                });
            }

            return Ok(new
            {
                statusCode = 200,
                data = summary
            });
        }

        [HttpGet("/api/Booking/CheckAvailability")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> CheckAvailability(
    int roomId,
    DateTime checkInDate,
    DateTime checkOutDate)
        {
            try
            {
                bool isAvailable =
                    await _bookingService.CheckRoomAvailabilityAsync(
                        roomId,
                        checkInDate,
                        checkOutDate);

                return Ok(new
                {
                    statusCode = 200,
                    isAvailable = isAvailable,
                    message = isAvailable
                        ? "This room is available for your selected dates."
                        : "This room is already booked for your selected dates."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    isAvailable = false,
                    message = ex.Message
                });
            }
        }

   

        [HttpGet("/Booking/HotelBookings/{hotelId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> HotelBookings(int hotelId)
        {
            int ownerId = GetLoggedInUserId();

            var bookings = await _bookingService.GetHotelBookingsAsync(
                hotelId, ownerId);

            if (bookings == null)
            {
                return NotFound(
                    "Hotel not found or you don't own this hotel.");
            }

            return View("~/Views/Booking/HotelBookings.cshtml", bookings);
        }
 
        [HttpGet("/Booking/MyBookings")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> MyBookingsView()
        {
            int userId = GetLoggedInUserId();

            var bookings = await _bookingService.GetMyBookingsAsync(userId);

            return View("~/Views/Booking/MyBookings.cshtml", bookings);
        }
    }
}
