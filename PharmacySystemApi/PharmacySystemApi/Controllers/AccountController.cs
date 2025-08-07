using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacySystemApi.Data;
using PharmacySystemApi.Dtos;
using PharmacySystemApi.Models;

namespace PharmacySystemApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly PharmacyDBContext _db;

        public AccountController(PharmacyDBContext db)
        {
            _db = db;

        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto reg)
        {
            if (await _db.Users.AnyAsync(u=>u.Username == reg.Username))
            {
                return BadRequest("UserName is already Exists");
            }
            var hashPass = PasswordHasher.Hash(reg.Password);
            var user = new User
            {
                Username = reg.Username,
                PasswordHash = hashPass,
                FullName = reg.FullName,
                Role = reg.Role,
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return Ok(new {Message ="User Registered Successfully "});
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto log)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == log.Username);
            if (user == null || !PasswordHasher.Verify(log.Password, user.PasswordHash))
            {
                return Unauthorized("Invalid Credintals ... ");
            }
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Role", user.Role);
            return Ok(new
            {
                Message = "Login Success",
                role = user.Role,
                username = user.Username

            });

        }
        [HttpPost("Logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Ok(new { Message = "Logged Out" });
        }
        [HttpGet("Current")]
        public IActionResult GetCurrentUser()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return Unauthorized();
            }
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");
            return Ok(new
            {
                userId , username , role 
            });
        }
    }
}
