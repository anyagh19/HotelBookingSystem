
using HotelBookingSystem.Models.Dtos;
using HotelBookingSystem.services.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace HotelBookingSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoomController : Controller
    {
        private readonly IRoomService _roomService;
        private readonly IHotelService _hotelService;

        public RoomController(
            IRoomService roomService,
            IHotelService hotelService)
        {
            _roomService = roomService;
            _hotelService = hotelService;
        }

        private int GetOwnerId()
        {
            var claim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("userId")?.Value
                ?? User.FindFirst("sub")?.Value;

            return int.TryParse(claim, out int ownerId)
                ? ownerId : 0;
        }

        private async Task LoadHotels(
            int ownerId,
            int? selectedHotelId = null)
        {
            var hotels = await _hotelService.GetHotelsByOwnerId(ownerId);

            ViewBag.Hotels = new SelectList(
                hotels,
                "Id",
                "Name",
                selectedHotelId
            );
        }

        [HttpGet]
        public async Task<IActionResult> CreateRoom(int? hotelId)
        {
            int ownerId = GetOwnerId();

            if (ownerId == 0)
                return Unauthorized();

            if (hotelId.HasValue)
            {
                var hotel = await _hotelService.GetHotelById(
                    hotelId.Value, ownerId);

                if (hotel == null)
                    return NotFound("Hotel not found or access denied.");
            }

            await LoadHotels(ownerId, hotelId);

            return View("~/Views/Admin/CreateRoom.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRoom(CreateRoomDto dto)
        {
            int ownerId = GetOwnerId();

            if (ownerId == 0)
                return Unauthorized();

            if (!ModelState.IsValid)
            {
                await LoadHotels(ownerId, dto.HotelId);

                return View("~/Views/Admin/CreateRoom.cshtml", dto);
            }

            var response = await _roomService.CreateRoom(dto, ownerId);

            if (response.StatusCode != 201)
            {
                ModelState.AddModelError("", response.Message);

                await LoadHotels(ownerId, dto.HotelId);

                return View("~/Views/Admin/CreateRoom.cshtml", dto);
            }

            TempData["SuccessMessage"] = response.Message;

            return RedirectToAction(
                nameof(HotelRooms),
                new { hotelId = dto.HotelId });
        }

        [HttpGet]
        public async Task<IActionResult> HotelRooms(int hotelId)
        {
            int ownerId = GetOwnerId();

            if (ownerId == 0)
                return Unauthorized();

            var hotel = await _hotelService.GetHotelById(
                hotelId, ownerId);

            if (hotel == null)
                return NotFound("Hotel not found or access denied.");

            var rooms = await _roomService.GetRoomsByHotelId(
                hotelId, ownerId);

            ViewBag.HotelName = hotel.Name;
            ViewBag.HotelId = hotelId;

            return View("~/Views/Admin/HotelRooms.cshtml", rooms);
        }

        [HttpGet]
        public async Task<IActionResult> Details(
            int roomId,
            int hotelId)
        {
            int ownerId = GetOwnerId();

            if (ownerId == 0)
                return Unauthorized();

            var room = await _roomService.GetRoomById(
                roomId, hotelId, ownerId);

            if (room == null)
                return NotFound("Room not found.");

            return View("~/Views/Admin/RoomDetails.cshtml", room);
        }

        [HttpGet]
        public async Task<IActionResult> EditRoom(
            int roomId,
            int hotelId)
        {
            int ownerId = GetOwnerId();

            if (ownerId == 0)
                return Unauthorized();

            var room = await _roomService.GetRoomById(
                roomId, hotelId, ownerId);

            if (room == null)
                return NotFound("Room not found.");

            var dto = new UpdateRoomDto
            {
                RoomNumber = room.RoomNumber,
                RoomType = room.RoomType,
                PricePerNight = room.PricePerNight,
                Capacity = room.Capacity,
                Description = room.Description,
                IsActive = room.IsActive
            };

            ViewBag.RoomId = roomId;
            ViewBag.HotelId = hotelId;

            return View("~/Views/Admin/EditRoom.cshtml", dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRoom(
            int roomId,
            int hotelId,
            UpdateRoomDto dto)
        {
            int ownerId = GetOwnerId();

            if (ownerId == 0)
                return Unauthorized();

            if (!ModelState.IsValid)
            {
                ViewBag.RoomId = roomId;
                ViewBag.HotelId = hotelId;

                return View("~/Views/Admin/EditRoom.cshtml", dto);
            }

            bool updated = await _roomService.UpdateRoom(
                roomId, hotelId, dto, ownerId);

            if (!updated)
            {
                ModelState.AddModelError(
                    "",
                    "Room not found or room number already exists."
                );

                ViewBag.RoomId = roomId;
                ViewBag.HotelId = hotelId;

                return View("~/Views/Admin/EditRoom.cshtml", dto);
            }

            TempData["SuccessMessage"] = "Room updated successfully.";

            return RedirectToAction(
                nameof(HotelRooms),
                new { hotelId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRoom(
            int roomId,
            int hotelId)
        {
            int ownerId = GetOwnerId();

            if (ownerId == 0)
                return Unauthorized();

            bool deleted = await _roomService.DeleteRoom(
                roomId, hotelId, ownerId);

            if (!deleted)
                return NotFound("Room not found.");

            TempData["SuccessMessage"] = "Room deleted successfully.";

            return RedirectToAction(
                nameof(HotelRooms),
                new { hotelId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleRoomStatus(
            int roomId,
            int hotelId)
        {
            int ownerId = GetOwnerId();

            if (ownerId == 0)
                return Unauthorized();

            var result = await _roomService.ToggleRoomStatus(
                roomId, hotelId, ownerId);

            if (result == null)
                return NotFound("Room not found.");

            TempData["SuccessMessage"] = result.Value
                ? "Room activated successfully."
                : "Room deactivated successfully.";

            return RedirectToAction(
                nameof(HotelRooms),
                new { hotelId });
        }
    }
}
