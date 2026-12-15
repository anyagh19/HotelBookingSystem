
using HotelBookingSystem.data;
using HotelBookingSystem.Models.Dtos;
using HotelBookingSystem.Models.Entities;
using HotelBookingSystem.services.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace HotelBookingSystem.services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserService _userService;
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _configuration;

        public AuthenticationService(
            ApplicationDbContext context,
            IUserService userService,
            IConfiguration configuration)
        {
            _context = context;
            _userService = userService;
            _configuration = configuration;
            _passwordHasher = new PasswordHasher<User>();
        }

        // ================= REGISTER =================

        public RegistrationResponseDto Register(RegistrationDto registrationDto)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                // Check whether email already exists
                bool emailExists = _context.Authentications
                    .Any(a => a.Email == registrationDto.Email);

                if (emailExists)
                {
                    throw new Exception("Email already registered.");
                }

                // Create User
                var user = new User
                {
                    FirstName = registrationDto.FirstName,
                    LastName = registrationDto.LastName,
                    role = registrationDto.Role
                };

                _context.Users.Add(user);
                _context.SaveChanges();

                // Hash password
                string passwordHash = _passwordHasher.HashPassword(
                    user,
                    registrationDto.Password
                );

                // Create Authentication
                var authentication = new Authentication
                {
                    Email = registrationDto.Email,
                    PasswordHash = passwordHash,
                    UserId = user.Id
                };

                _context.Authentications.Add(authentication);
                _context.SaveChanges();

                transaction.Commit();

                return new RegistrationResponseDto
                {
                    UserId = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = authentication.Email,
                    Role = user.role.ToString(),
                    StatusCode = 200,
                    Message = "Registration successful."
                };
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
        // ================= LOGIN =================

        public LoginResponseDto Login(LoginDto loginDto)
        {
            // 1. Find user by email
            var authentication = _context.Authentications
                .Include(a => a.User)
                .FirstOrDefault(a => a.Email == loginDto.Email);

            if (authentication == null)
            {
                return new LoginResponseDto
                {
                    statusCode = 401,
                    message = "Invalid email or password."
                };
            }

            // 2. Verify password
            var result = _passwordHasher.VerifyHashedPassword(
                authentication.User,
                authentication.PasswordHash,
                loginDto.Password
            );

            if (result == PasswordVerificationResult.Failed)
            {
                return new LoginResponseDto
                {
                   statusCode = 401,
                    message = "Invalid email or password."
                };
            }

            // 3. Generate Access Token
            string accessToken = GenerateAccessToken(authentication);

            // 4. Generate Refresh Token
            string refreshToken = Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(64)
            );

            // 5. Save Refresh Token
            authentication.RefreshToken = refreshToken;

            authentication.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(
                Convert.ToDouble(
                    _configuration["Jwt:RefreshTokenExpiryDays"]
                )
            );

            _context.SaveChanges();

            // 6. Return response
            return new LoginResponseDto
            {
                statusCode = 200,
                message = "Login successful.",
                accessToken = accessToken,
                refreshToken = refreshToken
            };
        }

        // ================= GENERATE ACCESS TOKEN =================

        private string GenerateAccessToken(Authentication authentication)
        {
            var user = authentication.User;

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.Id.ToString()
                ),

                new Claim(
                    ClaimTypes.Email,
                    authentication.Email
                ),

                new Claim(
                    ClaimTypes.Name,
                    user.FirstName
                ),

                new Claim(
                    ClaimTypes.Role,
                    user.role.ToString()
                )
            };

            string key = _configuration["Jwt:Key"]!;

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key)
            );

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256
            );

            double expiryMinutes = Convert.ToDouble(
                _configuration["Jwt:AccessTokenExpiryMinutes"]
            );

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // ================= LOGOUT =================

        public bool Logout(string email)
        {
            var authentication = _context.Authentications
                .FirstOrDefault(a => a.Email == email);

            if (authentication == null)
            {
                return false;
            }

            authentication.RefreshToken = null;
            authentication.RefreshTokenExpiryTime = DateTime.MinValue;

            _context.SaveChanges();

            return true;
        }
    }
}
