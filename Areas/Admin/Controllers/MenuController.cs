using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Yeni_Porto_Demo.Models;

namespace Yeni_Porto_Demo.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MenuController : Controller
    {
        //salama test
        private readonly MyDbContext _db;
        public MenuController(MyDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var menus = _db.Menus.Include(m => m.Children).Where(m => m.ParentId == null).ToList();
            return View(menus);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Parents = _db.Menus.Where(m => m.ParentId == null).ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Menu menu)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Parents = _db.Menus.Where(m => m.ParentId == null).ToList();
                return View(menu);
            }
            _db.Menus.Add(menu);
            _db.SaveChanges();
            return Redirect("/Admin/Menu/Index");
        }
    }
}