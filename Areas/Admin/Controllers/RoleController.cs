using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using Yeni_Porto_Demo.Models;

namespace Yeni_Porto_Demo.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RoleController : Controller
    {
        private readonly MyDbContext _dbcontext;

        public RoleController(MyDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public IActionResult Index()
        {
            var roles = _dbcontext.Roles.ToList();
            return View(roles);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Role());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Role role)
        {
            if (!ModelState.IsValid) return View(role);
            if (_dbcontext.Roles.Any(r => r.Name == role.Name))
            {
                ModelState.AddModelError("Name", "Bu adda rol artıq mövcuddur.");
                return View(role);
            }
            _dbcontext.Roles.Add(role);
            await _dbcontext.SaveChangesAsync();
            return Redirect("/Admin/Role/Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var role = _dbcontext.Roles.FirstOrDefault(r => r.Id == id);
            if (role == null) return NotFound();
            return View(role);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Role role)
        {
            if (!ModelState.IsValid) return View(role);
            var existing = _dbcontext.Roles.FirstOrDefault(r => r.Id == role.Id);
            if (existing == null) return NotFound();
            existing.Name = role.Name;
            await _dbcontext.SaveChangesAsync();
            return Redirect("/Admin/Role/Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var role = _dbcontext.Roles.FirstOrDefault(r => r.Id == id);
            if (role == null) return NotFound();
            return View(role);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var role = _dbcontext.Roles.FirstOrDefault(r => r.Id == id);
            if (role == null) return NotFound();
            _dbcontext.Roles.Remove(role);
            await _dbcontext.SaveChangesAsync();
            return Redirect("/Admin/Role/Index");
        }
    }
}