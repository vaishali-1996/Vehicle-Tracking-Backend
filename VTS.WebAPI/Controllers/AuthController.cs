using Microsoft.AspNetCore.Mvc;
using VTS.WebAPI.Data;
using VTS.WebAPI.Models.DTO;
using VTS.WebAPI.Services;

namespace VTS.WebAPI.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly VtsDbContext _context;
        private readonly JwtTokenService _jwtService;

        public AuthController(VtsDbContext context, JwtTokenService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequestDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(request);

            var user = _context.Users
                .FirstOrDefault(x => x.Email == request.Email
                                  && x.Password == request.Password);

            if (user == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password"
                });
            }

            var token = _jwtService.GenerateToken(user);

            return Ok(new LoginResponseDto
            {
                UserID = user.UserID,
                Name = user.Name,
                Token = token
            });
        }
    }
}
