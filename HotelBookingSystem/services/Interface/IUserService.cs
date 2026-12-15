using HotelBookingSystem.Models.Dtos;

namespace HotelBookingSystem.services.Interface
{
    public interface IUserService
    {
        public CreateUserResponseDto CreateUser(CreateUserDto createUserDto);
        
    }
}
