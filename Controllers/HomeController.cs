using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Yeni_Porto_Demo.Models;
using Yeni_Porto_Demo.ViewModels;

namespace Yeni_Porto_Demo.Controllers
{
    public class HomeController : BaseController
    {
        private readonly MyDbContext _dbContext;
        public HomeController(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IActionResult> Index()
        {
            SliderCategoryProductVM vm = new SliderCategoryProductVM
            {
                Categories = await _dbContext.Categories.ToListAsync(),
                Sliders = await _dbContext.Sliders.ToListAsync(),
                Products = await _dbContext.Products.Include(p => p.Category).OrderByDescending(p => p.Id).Take(8).ToListAsync(),
                Banners = await _dbContext.Banners.ToListAsync(),
                FeaturedProducts = await _dbContext.Products.Include(p => p.Category).Where(p => p.IsFeatured).Take(8).ToListAsync(),
                TopRatedProducts = await _dbContext.Products.Include(p => p.Category).Where(p => p.IsTopRated).OrderByDescending(p => p.Rating).Take(3).ToListAsync(),
                BestSellingProducts = await _dbContext.Products.Include(p => p.Category).Where(p => p.IsBestSelling).OrderByDescending(p => p.Id).Take(3).ToListAsync(),
                LatestProducts = await _dbContext.Products.Include(p => p.Category).OrderByDescending(p => p.Id).Take(3).ToListAsync()
            };
            return View(vm);
        }

        [Authorize]
        public async Task<IActionResult> MyAccount()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (email == null)
            {
                return RedirectToAction("Login");
            }
            var user = await _dbContext.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role).FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                return RedirectToAction("Login");
            }
            return View(user);
        }

        public IActionResult ContactUs()
        {
            return View();
        }

        public IActionResult Blog()
        {
            return View();
        }

        public IActionResult AboutUs()
        {
            return View();
        }
    }
}