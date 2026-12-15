using HotelBookingSystem.Models.Dtos;

namespace HotelBookingSystem.services.Interface
{
    public interface IAuthenticationService
    {
        public RegistrationResponseDto Register(RegistrationDto registrationDto);
        public LoginResponseDto Login(LoginDto loginDto);
        public bool Logout(string email);
    }
}
