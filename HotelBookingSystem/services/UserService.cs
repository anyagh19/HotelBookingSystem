using HotelBookingSystem.data;
using HotelBookingSystem.Models.Dtos;
using HotelBookingSystem.Models.Entities;
using HotelBookingSystem.services.Interface;

namespace HotelBookingSystem.services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public CreateUserResponseDto CreateUser(CreateUserDto createUserDto)
        {
            var user = new User
            {
                FirstName = createUserDto.FirstName,
                LastName = createUserDto.LastName,
                role = Role.User
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return new CreateUserResponseDto
            {
                statusCode = 201,
                message = "User created successfully."
            };
        }
    }
}