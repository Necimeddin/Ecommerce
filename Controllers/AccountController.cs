using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Yeni_Porto_Demo.Models;
using Yeni_Porto_Demo.NotificationServices;

namespace Yeni_Porto_Demo.Controllers
{
    public class AccountController : BaseController
    {
        private readonly MyDbContext _dbContext;
        public AccountController(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(User model)
        {
            if (!ModelState.IsValid) return View(model);
            if (await _dbContext.Users.AnyAsync(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Bu email artıq qeydiyyatdan keçib");
                return View(model);
            }
            _dbContext.Users.Add(model);
            await _dbContext.SaveChangesAsync();
            var userRole = await _dbContext.Roles.FirstOrDefaultAsync(r => r.Name == "User");
            if (userRole != null)
            {
                var newUserRole = new UserRole
                {
                    UserId = model.Id,
                    RoleId = userRole.Id
                };
                _dbContext.UserRoles.Add(newUserRole);
                await _dbContext.SaveChangesAsync();
            }
            var telegramService = new TelegramService();
            string message = $"Yeni istifadəçi qeydiyyatdan keçdi!\n👤 Username: {model.Username}\n📧 Email: {model.Email}";
            await telegramService.SendMessageAsync(message);
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _dbContext.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.RolePermissions).ThenInclude(rp => rp.Permission).FirstOrDefaultAsync(u => u.Email == email && u.Password == password && u.IsActive);
            if (user == null)
            {
                ModelState.AddModelError("", "Email və ya şifrə yanlışdır");
                return View();
            }
            // CLAIM-lər
            var claims = new List<Claim>
            {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email)
            };

            // Rollar
            foreach (var role in user.UserRoles.Select(ur => ur.Role))
            {
                claims.Add(new Claim(ClaimTypes.Role, role.Name));

                // Rollara bağlı permission-lar
                foreach (var permission in role.RolePermissions.Select(rp => rp.Permission))
                {
                    claims.Add(new Claim("Permission", permission.Key));
                }
            }
            var claimsIdentity = new ClaimsIdentity(claims, "CookieAuth");
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTime.UtcNow.AddHours(2)
            };
            await HttpContext.SignInAsync("CookieAuth", new ClaimsPrincipal(claimsIdentity), authProperties);
            return Redirect("/Home/Index");
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToAction("Login", "Account", new { area = "" });
        }
    }
}