
using HotelBookingSystem.Models.Dtos;
using HotelBookingSystem.services.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace HotelBookingSystem.Controllers
{
    [Route("api/[controller]")]
    public class AuthenticationController : Controller
    {
        private readonly services.Interface.IAuthenticationService _authenticationService;

        public AuthenticationController(
            services.Interface.IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        // ================= MVC LOGIN GET =================

        [HttpGet("~/Authentication/Login")]
        public IActionResult Login()
        {
            return View("~/Views/Authentication/Login.cshtml");
        }

        // ================= MVC LOGIN POST =================

        [HttpPost("~/Authentication/Login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginView(LoginDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Authentication/Login.cshtml", dto);
            }

            try
            {
                var response = _authenticationService.Login(dto);

                if (response.statusCode != 200)
                {
                    ModelState.AddModelError("", response.message);
                    return View("~/Views/Authentication/Login.cshtml", dto);
                }

                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(response.accessToken);

                string? userId = jwt.Claims
                    .FirstOrDefault(c =>
                        c.Type == ClaimTypes.NameIdentifier ||
                        c.Type == "nameid" ||
                        c.Type == "sub")?.Value;

                string? email = jwt.Claims
                    .FirstOrDefault(c =>
                        c.Type == ClaimTypes.Email ||
                        c.Type == "email")?.Value;

                string? firstName = jwt.Claims
                    .FirstOrDefault(c =>
                        c.Type == ClaimTypes.Name ||
                        c.Type == "unique_name" ||
                        c.Type == "name")?.Value;

                string? role = jwt.Claims
                    .FirstOrDefault(c =>
                        c.Type == ClaimTypes.Role ||
                        c.Type == "role")?.Value;

                if (string.IsNullOrEmpty(email) ||
                    string.IsNullOrEmpty(role))
                {
                    ModelState.AddModelError(
                        "",
                        "Unable to read user information from token."
                    );

                    return View("~/Views/Authentication/Login.cshtml", dto);
                }

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, userId ?? ""),
                    new Claim(ClaimTypes.Email, email),
                    new Claim(ClaimTypes.Name, firstName ?? email),
                    new Claim(ClaimTypes.Role, role)
                };

                var identity = new ClaimsIdentity(claims, "Cookies");
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(
                    "Cookies",
                    principal,
                    new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                    }
                );

                Response.Cookies.Append(
                    "AccessToken",
                    response.accessToken!,
                    new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = Request.IsHttps,
                        SameSite = SameSiteMode.Strict,
                        Expires = DateTimeOffset.UtcNow.AddMinutes(15)
                    }
                );

                Response.Cookies.Append(
                    "RefreshToken",
                    response.refreshToken!,
                    new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = Request.IsHttps,
                        SameSite = SameSiteMode.Strict,
                        Expires = DateTimeOffset.UtcNow.AddDays(7)
                    }
                );

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View("~/Views/Authentication/Login.cshtml", dto);
            }
        }

        // ================= MVC REGISTRATION GET =================

        [HttpGet("~/Authentication/Registration")]
        public IActionResult Registration()
        {
            return View("~/Views/Authentication/Registration.cshtml");
        }

        // ================= MVC REGISTRATION POST =================

        [HttpPost("~/Authentication/Register")]
        [ValidateAntiForgeryToken]
        public IActionResult RegisterView(RegistrationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Authentication/Registration.cshtml", dto);
            }

            try
            {
                var response = _authenticationService.Register(dto);

                if (response.StatusCode == 200)
                {
                    TempData["SuccessMessage"] = response.Message;

                    return Redirect("/Authentication/Login");
                }

                ModelState.AddModelError("", response.Message);

                return View("~/Views/Authentication/Registration.cshtml", dto);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View("~/Views/Authentication/Registration.cshtml", dto);
            }
        }

        // ================= API REGISTER =================

        [HttpPost("register")]
        public IActionResult Register(RegistrationDto registrationDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var response = _authenticationService.Register(registrationDto);

                return StatusCode(response.StatusCode, response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ================= API LOGIN =================

        [HttpPost("login")]
        public IActionResult LoginApi(LoginDto loginDto)
        {
            try
            {
                var response = _authenticationService.Login(loginDto);

                if (response.statusCode != 200)
                {
                    return Unauthorized(response);
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ================= MVC LOGOUT =================

        [HttpPost("~/Authentication/LogoutView")]
        [Authorize(AuthenticationSchemes = "Cookies")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogoutView()
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;

            if (!string.IsNullOrEmpty(email))
            {
                _authenticationService.Logout(email);
            }

            await HttpContext.SignOutAsync("Cookies");

            Response.Cookies.Delete("AccessToken");
            Response.Cookies.Delete("RefreshToken");

            return RedirectToAction("Index", "Home");
        }

        // ================= API LOGOUT =================

        [HttpPost("logout")]
        [Authorize(AuthenticationSchemes =
            JwtBearerDefaults.AuthenticationScheme)]
        public IActionResult Logout()
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrEmpty(email))
            {
                return Unauthorized();
            }

            bool result = _authenticationService.Logout(email);

            if (!result)
            {
                return NotFound(new
                {
                    message = "User not found."
                });
            }

            return Ok(new
            {
                message = "Logout successful."
            });
        }
    }
}
