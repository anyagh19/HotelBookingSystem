
using HotelBookingSystem.data;
using HotelBookingSystem.Models.Dtos;
using HotelBookingSystem.Models.Entities;
using HotelBookingSystem.services.Interface;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.services
{
    public class RoomService : IRoomService
    {
        private readonly ApplicationDbContext _context;

        public RoomService(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. CREATE ROOM
        public async Task<CreateRoomResponseDto> CreateRoom(
            CreateRoomDto dto, int ownerId)
        {
            var hotel = await _context.Hotels
                .FirstOrDefaultAsync(h =>
                    h.Id == dto.HotelId &&
                    h.OwnerId == ownerId);

            if (hotel == null)
            {
                return new CreateRoomResponseDto
                {
                    StatusCode = 404,
                    Message = "Hotel not found or access denied."
                };
            }

            bool exists = await _context.Rooms.AnyAsync(r =>
                r.HotelId == dto.HotelId &&
                r.RoomNumber == dto.RoomNumber);

            if (exists)
            {
                return new CreateRoomResponseDto
                {
                    StatusCode = 409,
                    Message = "Room number already exists in this hotel."
                };
            }

            var room = new Room
            {
                HotelId = dto.HotelId,
                RoomNumber = dto.RoomNumber,
                RoomType = dto.RoomType,
                PricePerNight = dto.PricePerNight,
                Capacity = dto.Capacity,
                Description = dto.Description,
                IsActive = dto.IsActive
            };

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            return new CreateRoomResponseDto
            {
                StatusCode = 201,
                Message = "Room created successfully.",
                RoomId = room.Id,
                HotelId = room.HotelId,
                RoomNumber = room.RoomNumber,
                RoomType = room.RoomType,
                PricePerNight = room.PricePerNight,
                Capacity = room.Capacity,
                Description = room.Description,
                IsActive = room.IsActive
            };
        }

        public async Task<List<RoomDetailsDto>> GetRoomsByHotelId(
            int hotelId, int ownerId)
        {
            return await _context.Rooms
                .Where(r =>
                    r.HotelId == hotelId &&
                    r.Hotel.OwnerId == ownerId)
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
                })
                .ToListAsync();
        }

        public async Task<RoomDetailsDto?> GetRoomById(
            int roomId, int hotelId, int ownerId)
        {
            return await _context.Rooms
                .Where(r =>
                    r.Id == roomId &&
                    r.HotelId == hotelId &&
                    r.Hotel.OwnerId == ownerId)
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
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateRoom(
            int roomId, int hotelId,
            UpdateRoomDto dto, int ownerId)
        {
            var room = await _context.Rooms
                .FirstOrDefaultAsync(r =>
                    r.Id == roomId &&
                    r.HotelId == hotelId &&
                    r.Hotel.OwnerId == ownerId);

            if (room == null)
                return false;

            bool duplicate = await _context.Rooms.AnyAsync(r =>
                r.HotelId == hotelId &&
                r.RoomNumber == dto.RoomNumber &&
                r.Id != roomId);

            if (duplicate)
                return false;

            room.RoomNumber = dto.RoomNumber;
            room.RoomType = dto.RoomType;
            room.PricePerNight = dto.PricePerNight;
            room.Capacity = dto.Capacity;
            room.Description = dto.Description;
            room.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            return true;
        }


        public async Task<bool> DeleteRoom(
            int roomId, int hotelId, int ownerId)
        {
            var room = await _context.Rooms
                .FirstOrDefaultAsync(r =>
                    r.Id == roomId &&
                    r.HotelId == hotelId &&
                    r.Hotel.OwnerId == ownerId);

            if (room == null)
                return false;

            _context.Rooms.Remove(room);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool?> ToggleRoomStatus(
    int roomId, int hotelId, int ownerId)
        {
            var room = await _context.Rooms
                .FirstOrDefaultAsync(r =>
                    r.Id == roomId &&
                    r.HotelId == hotelId &&
                    r.Hotel.OwnerId == ownerId);

            if (room == null)
                return null;

            room.IsActive = !room.IsActive;

            await _context.SaveChangesAsync();

            return room.IsActive;
        }
    }
}
