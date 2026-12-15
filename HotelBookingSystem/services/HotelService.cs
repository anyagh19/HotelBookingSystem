using HotelBookingSystem.data;
//using HotelBookingSystem.Data;
using HotelBookingSystem.Models.Dtos;
using HotelBookingSystem.Models.Entities;
using HotelBookingSystem.services.Interface;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.services
{
    public class HotelService : IHotelService
    {
        private readonly ApplicationDbContext _context;

        public HotelService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<CreateHotelResponseDto> CreateHotel(CreateHotelDto dto, int ownerId)
        {
            var hotel = new Hotel
            {
                OwnerId = ownerId,
                Name = dto.Name,
                Address = dto.Address,
                City = dto.City,
                Country = dto.Country,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                Website = dto.Website,
                NumberOfRooms = dto.NumberOfRooms
            };

            _context.Hotels.Add(hotel);
            await _context.SaveChangesAsync();

            return new CreateHotelResponseDto
            {
                StatusCode = 201,
                Message = "Hotel registered successfully",
                HotelId = hotel.Id,
                Name = hotel.Name,
                Address = hotel.Address,
                City = hotel.City,
                Country = hotel.Country,
                PhoneNumber = hotel.PhoneNumber,
                Email = hotel.Email,
                Website = hotel.Website,
                NumberOfRooms = hotel.NumberOfRooms
            };
        }

        public async Task<List<HotelProfileDto>> GetHotelsByOwnerId(int ownerId)
        {
            return await _context.Hotels
                .Where(h => h.OwnerId == ownerId)
                .Select(h => new HotelProfileDto
                {
                    Id = h.Id,
                    Name = h.Name,
                    Address = h.Address,
                    City = h.City,
                    Country = h.Country,
                    PhoneNumber = h.PhoneNumber,
                    Email = h.Email,
                    Website = h.Website,
                    NumberOfRooms = h.NumberOfRooms
                })
                .ToListAsync();
        }

        public async Task<HotelProfileDto?> GetHotelById(int hotelId, int ownerId)
        {
            return await _context.Hotels
                .Where(h => h.Id == hotelId && h.OwnerId == ownerId)
                .Select(h => new HotelProfileDto
                {
                    Id = h.Id,
                    Name = h.Name,
                    Address = h.Address,
                    City = h.City,
                    Country = h.Country,
                    PhoneNumber = h.PhoneNumber,
                    Email = h.Email,
                    Website = h.Website,
                    NumberOfRooms = h.NumberOfRooms
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateHotel(
    int hotelId, UpdateHotelDto dto, int ownerId)
        {
            var hotel = await _context.Hotels
                .FirstOrDefaultAsync(h =>
                    h.Id == hotelId && h.OwnerId == ownerId);

            if (hotel == null)
                return false;

            hotel.Name = dto.Name;
            hotel.Address = dto.Address;
            hotel.City = dto.City;
            hotel.Country = dto.Country;
            hotel.PhoneNumber = dto.PhoneNumber;
            hotel.Email = dto.Email;
            hotel.Website = dto.Website;
            hotel.NumberOfRooms = dto.NumberOfRooms;

            await _context.SaveChangesAsync();

            return true;
        }


        public async Task<List<HotelSearchDto>> SearchHotelsByDestination(
            string destination)
        {
            if (string.IsNullOrWhiteSpace(destination))
                return new List<HotelSearchDto>();

            destination = destination.Trim();

            return await _context.Hotels
                .Where(h =>
                    h.City.Contains(destination) ||
                    h.Country.Contains(destination) ||
                    h.Address.Contains(destination))
                .Select(h => new HotelSearchDto
                {
                    Id = h.Id,
                    Name = h.Name,
                    Address = h.Address,
                    City = h.City,
                    Country = h.Country,
                    NumberOfRooms = h.NumberOfRooms
                })
                .ToListAsync();
        }

        public async Task<HotelDetailsDto?> GetHotelDetailsAsync(int id)
        {
            var hotel = await _context.Hotels
                .Include(h => h.Rooms)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hotel == null)
            {
                return null;
            }

            return new HotelDetailsDto
            {
                Id = hotel.Id,
                Name = hotel.Name,
                Address = hotel.Address,
                City = hotel.City,
                Country = hotel.Country,
                NumberOfRooms = hotel.NumberOfRooms,

                Rooms = hotel.Rooms
                    .Where(r => r.IsActive == true)
                    .Select(r => new RoomDetailsDto
                    {
                        Id = r.Id,
                        HotelId = r.HotelId,
                        RoomNumber = r.RoomNumber,
                        RoomType = r.RoomType,
                        PricePerNight = r.PricePerNight,
                        Capacity = r.Capacity,
                        Description = r.Description,
                        IsActive = r.IsActive
                    }).ToList()
            };
        }
    }
}