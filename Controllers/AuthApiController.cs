using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Yeni_Porto_Demo.Models;
using Yeni_Porto_Demo.Services;

namespace Yeni_Porto_Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthApiController : Controller
    {
        private readonly MyDbContext _db;
        private readonly JwtService _jwtService;
        public AuthApiController(MyDbContext db, JwtService jwtService)
        {
            _db = db;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (await _db.Users.AnyAsync(u => u.Email == model.Email)) return BadRequest(new { message = "Bu email artıq qeydiyyatdan keçib" });
            _db.Users.Add(model);
            await _db.SaveChangesAsync();

            var userRole = await _db.Roles.FirstOrDefaultAsync(r => r.Name == "User");
            if (userRole != null)
            {
                _db.UserRoles.Add(new UserRole
                {
                    UserId = model.Id,
                    RoleId = userRole.Id
                });
                await _db.SaveChangesAsync();
            }
            return Ok(new { message = "User yaradıldı" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest model)
        {
            var user = await _db.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role).FirstOrDefaultAsync(u => u.Email == model.Email && u.Password == model.Password && u.IsActive);
            if (user == null) return Unauthorized(new { message = "Email və ya şifrə yanlışdır" });
            var token = _jwtService.GenerateToken(user);
            return Ok(new { token });
        }
    }
    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}