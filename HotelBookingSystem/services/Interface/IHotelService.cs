using HotelBookingSystem.Models.Dtos;

namespace HotelBookingSystem.services.Interface
{
    public interface IHotelService
    {
       public  Task<CreateHotelResponseDto> CreateHotel(CreateHotelDto createHotelDto, int ownerId);
        Task<List<HotelProfileDto>> GetHotelsByOwnerId(int ownerId);

        Task<HotelProfileDto?> GetHotelById(int hotelId, int ownerId);

        Task<bool> UpdateHotel(int hotelId, UpdateHotelDto dto, int ownerId);
        Task<List<HotelSearchDto>> SearchHotelsByDestination(string destination);
        Task<HotelDetailsDto?> GetHotelDetailsAsync(int id);
    }
}