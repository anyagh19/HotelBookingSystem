using HotelBookingSystem.Models.Dtos;
using HotelBookingSystem.services.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace HotelBookingSystem.Controllers
{
    public class HotelController : Controller
    {
        private readonly IHotelService _hotelService;

        public HotelController(IHotelService hotelService)
        {
            _hotelService = hotelService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Dashboard()
        {
            return View("~/Views/Admin/Dashboard.cshtml");
        }


        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }



        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult CreateHotel()
        {
            return View("~/Views/Admin/MyHotel.cshtml");
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateHotel(CreateHotelDto dto)
        {
            var ownerIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("userId")?.Value
                ?? User.FindFirst("sub")?.Value;

            if (!int.TryParse(ownerIdClaim, out int ownerId))
            {
                return Unauthorized("Invalid or missing OwnerId in JWT.");
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Admin/MyHotel.cshtml", dto);
            }

            var response = await _hotelService.CreateHotel(dto, ownerId);

            return StatusCode(response.StatusCode, response);
        }


        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> MyProfile()
        {
            int ownerId = GetOwnerId();

            if (ownerId == 0)
                return Unauthorized();

            var hotels = await _hotelService.GetHotelsByOwnerId(ownerId);

            return View("~/Views/Admin/MyProfile.cshtml", hotels);
        }


        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateHotel(int id)
        {
            int ownerId = GetOwnerId();

            if (ownerId == 0)
                return Unauthorized();

            var hotel = await _hotelService.GetHotelById(id, ownerId);

            if (hotel == null)
                return NotFound();

            var dto = new UpdateHotelDto
            {
                Name = hotel.Name,
                Address = hotel.Address,
                City = hotel.City,
                Country = hotel.Country,
                PhoneNumber = hotel.PhoneNumber,
                Email = hotel.Email,
                Website = hotel.Website,
                NumberOfRooms = hotel.NumberOfRooms
            };

            ViewBag.HotelId = id;

            return View("~/Views/Admin/UpdateHotel.cshtml", dto);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateHotel(int id, UpdateHotelDto dto)
        {
            int ownerId = GetOwnerId();

            if (ownerId == 0)
                return Unauthorized();

            if (!ModelState.IsValid)
            {
                ViewBag.HotelId = id;
                return View("~/Views/Admin/UpdateHotel.cshtml", dto);
            }

            var updated = await _hotelService.UpdateHotel(id, dto, ownerId);

            if (!updated)
                return NotFound();

            return RedirectToAction(nameof(MyProfile));
        }

     
        private int GetOwnerId()
        {
            var ownerIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("userId")?.Value
                ?? User.FindFirst("sub")?.Value;

            return int.TryParse(ownerIdClaim, out int ownerId)
                ? ownerId
                : 0;
        }

        [HttpGet]
        public async Task<IActionResult> HotelDashboard(int hotelId)
        {
            int ownerId = GetOwnerId();

            if (ownerId == 0)
                return Unauthorized();

            var hotel = await _hotelService.GetHotelById(
                hotelId, ownerId);

            if (hotel == null)
                return NotFound("Hotel not found or access denied.");

            ViewBag.HotelId = hotel.Id;
            ViewBag.HotelName = hotel.Name;

            return View("~/Views/Admin/HotelDashboard.cshtml");
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchHotels(
           [FromQuery] string destination)
        {
            if (string.IsNullOrWhiteSpace(destination))
            {
                return BadRequest(new
                {
                    message = "Please enter a destination."
                });
            }

            var hotels = await _hotelService
                .SearchHotelsByDestination(destination);

            return Ok(new
            {
                count = hotels.Count,
                hotels = hotels
            });
        }
 
        [HttpGet]
        public async Task<IActionResult> Search(string destination)
        {
            if (string.IsNullOrWhiteSpace(destination))
            {
                TempData["SearchError"] = "Please enter a destination.";
                return RedirectToAction(nameof(Index));
            }

            var hotels = await _hotelService.SearchHotelsByDestination(destination);

            ViewBag.Destination = destination;

            return View("~/Views/User/SearchResults.cshtml", hotels);
        }

        public async Task<IActionResult> Details(int id)
        {
            var hotel = await _hotelService.GetHotelDetailsAsync(id);

            if (hotel == null)
            {
                return NotFound();
            }

            return View(hotel);
        }


    }
}