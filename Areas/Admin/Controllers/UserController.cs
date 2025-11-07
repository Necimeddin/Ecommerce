using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Yeni_Porto_Demo.Models;

namespace Yeni_Porto_Demo.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserController : Controller
    {
        private readonly MyDbContext _dbcontext;
        public UserController(MyDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _dbcontext.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ToListAsync();
            return View(users);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Roles = _dbcontext.Roles.ToList();
            return View(new User());
        }

        [HttpPost]
        public async Task<IActionResult> Create(User user, List<int> selectedRoles)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Roles = _dbcontext.Roles.ToList();
                return View(user);
            }
            // Default olaraq aktiv olsun
            user.IsActive = true;
            _dbcontext.Users.Add(user);
            await _dbcontext.SaveChangesAsync();
            // Rolları əlavə et
            if (selectedRoles != null && selectedRoles.Any())
            {
                foreach (var roleId in selectedRoles)
                {
                    _dbcontext.UserRoles.Add(new UserRole
                    {
                        UserId = user.Id,
                        RoleId = roleId
                    });
                }
                await _dbcontext.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var user = _dbcontext.Users.Include(u => u.UserRoles).FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            ViewBag.Roles = _dbcontext.Roles.ToList();
            ViewBag.SelectedRoles = user.UserRoles.Select(ur => ur.RoleId).ToList();
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(User user, List<int> selectedRoles)
        {
            ModelState.Remove("Password");
            if (!ModelState.IsValid)
            {
                ViewBag.Roles = _dbcontext.Roles.ToList();
                ViewBag.SelectedRoles = selectedRoles;
                return View(user);
            }
            var existing = _dbcontext.Users.Include(u => u.UserRoles).FirstOrDefault(u => u.Id == user.Id);
            if (existing == null) return NotFound();
            existing.Username = user.Username;
            existing.Email = user.Email;
            existing.IsActive = user.IsActive;
            _dbcontext.UserRoles.RemoveRange(existing.UserRoles);
            if (selectedRoles != null && selectedRoles.Any())
            {
                foreach (var roleId in selectedRoles)
                {
                    _dbcontext.UserRoles.Add(new UserRole
                    {
                        UserId = existing.Id,
                        RoleId = roleId
                    });
                }
            }
            await _dbcontext.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var user = _dbcontext.Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = _dbcontext.Users.Include(u => u.UserRoles).FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            _dbcontext.UserRoles.RemoveRange(user.UserRoles);
            _dbcontext.Users.Remove(user);
            await _dbcontext.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}