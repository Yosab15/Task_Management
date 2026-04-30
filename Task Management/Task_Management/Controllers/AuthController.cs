using BLL.DTOs;
using BLL.Helper;
using DAL.Database;
using DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Task_Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly AppDbContext _context;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public AuthController(IConfiguration config, AppDbContext context, ILogger<ExceptionMiddleware> logger)
        {
            _config = config;
            _context = context;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == dto.Username);

            if (user == null)
            {
                _logger.LogWarning($"Login failed: {dto.Username} not found");
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid username or password"
                });
            }

            var hashedPassword = PasswordHelper.HashPassword(dto.Password);

            if (user.PasswordHash != hashedPassword)
            {
                _logger.LogWarning($"Login failed: {dto.Username} provided invalid password");
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid username or password"
                });
            }
            var token = GenerateToken(user);

            return Ok(new
            {
                success = true,
                token = token
            });
        }
        private string GenerateToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim("UserId", user.Id.ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            var userExists = _context.Users
                .Any(u => u.Username == dto.Username);
            if (userExists)
            {
                _logger.LogWarning($"Registration failed: {dto.Username} already exists");
                return BadRequest(new
                {
                    success = false,
                    message = "User already exists"
                });
            }
            var user = new User
            {
                Username = dto.Username,
                PasswordHash = PasswordHelper.HashPassword(dto.Password)
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message = "User registered successfully"
            });
        }
    }
}