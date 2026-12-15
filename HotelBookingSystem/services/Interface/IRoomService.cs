using HotelBookingSystem.Models.Dtos;

namespace HotelBookingSystem.services.Interface
{
    public interface IRoomService
    {
        Task<CreateRoomResponseDto> CreateRoom(
            CreateRoomDto dto, int ownerId);

        Task<List<RoomDetailsDto>> GetRoomsByHotelId(
            int hotelId, int ownerId);

        Task<RoomDetailsDto?> GetRoomById(
            int roomId, int hotelId, int ownerId);

        Task<bool> UpdateRoom(
            int roomId, int hotelId, UpdateRoomDto dto, int ownerId);

        Task<bool> DeleteRoom(
            int roomId, int hotelId, int ownerId);

        Task<bool?> ToggleRoomStatus(
    int roomId, int hotelId, int ownerId);
    }
}