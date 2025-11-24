using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Yeni_Porto_Demo.Models;
using Yeni_Porto_Demo.ViewModels;

namespace Yeni_Porto_Demo.Controllers
{
    public class ProductController : BaseController
    {
        private readonly MyDbContext _dbcontext;

        public ProductController(MyDbContext dbContext)
        {
            _dbcontext = dbContext;
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _dbcontext.Products.Include(p => p.Category).Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();
            // Home-da göstərilən şəkil əsas olaraq istifadə olunur
            var homeImage = product.Image; // Home-da göstərilən şəkil
            var allImages = new List<string>();
            // Home şəkilinin tam URL-i
            var homeImageUrl = "/assets/images/demoes/demo1/products/" + homeImage;
            allImages.Add(homeImageUrl);
            foreach (var img in product.ProductImages)
            {
                // Database-dəki şəkillərin URL-i
                var imgUrl = "/assets/images/products/" + img.ImageUrl;
                if (imgUrl != homeImageUrl) allImages.Add(imgUrl);
            }
            var reviews = await _dbcontext.Reviews
                .Where(r => r.ProductId == id)
                .OrderByDescending(r => r.Date)
                .ToListAsync();

            var relatedProducts = await _dbcontext.Products
                .Include(p => p.ProductImages)
                .Where(p => p.CategoryId == product.CategoryId && p.Id != product.Id)
                .Take(5)
                .ToListAsync();

            var vm = new ProductDetailsVM
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                OldPrice = product.OldPrice,
                StockCount = product.StockCount,
                Images = allImages,    
                Thumbnails = allImages,
                IsHot = product.IsHot,
                IsSale = product.IsSale,
                DiscountPercent = product.DiscountPercent,
                IsFeatured = product.IsFeatured,
                IsTopRated = product.IsTopRated,
                IsBestSelling = product.IsBestSelling,
                Rating = product.Rating,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.Name,
                Colors = new List<string> { "Red", "Blue", "Green" },
                Sizes = new List<string> { "S", "M", "L", "XL" },
                Reviews = reviews.Select(r => new ReviewVM
                {
                    ProductId = r.ProductId,
                    Name = r.Name,
                    Email = r.Email,
                    Comment = r.Comment,
                    Rating = r.Rating,
                    Date = r.Date,
                    Image = string.IsNullOrEmpty(r.Image) ? "/assets/images/clients/client1.png" : r.Image
                }).ToList(),
                RelatedProducts = relatedProducts
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> AddReview(ReviewVM review)
        {
            if (!User.Identity.IsAuthenticated)
            {
                TempData["ErrorMessage"] = "Rəy yazmaq üçün əvvəlcə Log in olmalısınız!";
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Məlumat düzgün daxil edilməyib.";
                return RedirectToAction("Details", new { id = review.ProductId });
            }
            string userName = User.Identity.Name ?? "Anonymous";
            string? userEmail = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var newReview = new Review
            {
                ProductId = review.ProductId,
                Name = userName,
                Email = userEmail ?? "noemail@example.com",
                Comment = review.Comment,
                Rating = review.Rating,
                Date = DateTime.Now,
                Image = "/assets/images/clients/default.jpg"
            };
            _dbcontext.Reviews.Add(newReview);
            await _dbcontext.SaveChangesAsync();
            TempData["SuccessMessage"] = "Rəyiniz uğurla əlavə olundu!";
            return RedirectToAction("Details", new { id = review.ProductId });
        }

        public async Task<IActionResult> ByCategory(int categoryId)
        {
            var category = await _dbcontext.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == categoryId);
            if (category == null) return NotFound();
            var vm = new SliderCategoryProductVM
            {
                Categories = await _dbcontext.Categories.ToListAsync(),
                Products = category.Products.ToList()
            };
            return View(vm);
        }

        public async Task<IActionResult> Search(string q, int? cat)
        {
            var products = await _dbcontext.Products.Include(p => p.Category).Where(p => (string.IsNullOrEmpty(q) || p.Name.Contains(q)) && (!cat.HasValue || p.CategoryId == cat)).ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> All()
        {
            var products = await _dbcontext.Products.Include(p => p.Category).Include(p => p.ProductImages).ToListAsync();
            var vm = new SliderCategoryProductVM
            {
                Products = products,
                Categories = await _dbcontext.Categories.ToListAsync()
            };
            return View(vm);
        }
        public async Task<IActionResult> HotProducts()
        {
            var hotProducts = await _dbcontext.Products.Include(p => p.Category).Include(p => p.ProductImages).Where(p => p.IsHot).ToListAsync();
            var vm = new SliderCategoryProductVM
            {
                Products = hotProducts,
                Categories = await _dbcontext.Categories.ToListAsync()
            };
            return View(vm);
        }
    }
}