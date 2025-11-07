using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Yeni_Porto_Demo.Models;

namespace Yeni_Porto_Demo.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RolePermissionController : Controller
    {
        private readonly MyDbContext _dbcontext;
        public RolePermissionController(MyDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<IActionResult> Index()
        {
            var roles = await _dbcontext.Roles.Include(r => r.RolePermissions).ThenInclude(rp => rp.Permission).ToListAsync();
            return View(roles);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var role = await _dbcontext.Roles.Include(r => r.RolePermissions).ThenInclude(rp => rp.Permission).FirstOrDefaultAsync(r => r.Id == id);
            if (role == null) return NotFound();
            var allPermissions = await _dbcontext.Permissions.ToListAsync();
            var selectedPermissions = role.RolePermissions.Select(rp => rp.PermissionId).ToList();
            ViewBag.Role = role;
            ViewBag.AllPermissions = allPermissions;
            ViewBag.SelectedPermissions = selectedPermissions;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int roleId, List<int> selectedPermissions)
        {
            var role = await _dbcontext.Roles.Include(r => r.RolePermissions).FirstOrDefaultAsync(r => r.Id == roleId);
            if (role == null) return NotFound();
            // köhnə icazələri sil
            _dbcontext.RolePermissions.RemoveRange(role.RolePermissions);
            // yeni icazələri əlavə et
            if (selectedPermissions != null && selectedPermissions.Any())
            {
                foreach (var permId in selectedPermissions)
                {
                    _dbcontext.RolePermissions.Add(new RolePermission
                    {
                        RoleId = roleId,
                        PermissionId = permId
                    });
                }
            }
            await _dbcontext.SaveChangesAsync();
            TempData["Success"] = $"'{role.Name}' rolu üçün icazələr yeniləndi.";
            return RedirectToAction(nameof(Index));
        }
    }
}