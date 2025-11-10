using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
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
            // Əsas şəkil (Home-dakı)
            var mainImage = product.Image;
            // Əlavə şəkillər və thumbnail-lər
            var images = new List<string>();
            var thumbnails = new List<string>();
            foreach (var productImage in product.ProductImages)
            {
                images.Add(productImage.ImageUrl);
                thumbnails.Add(productImage.ImageUrl);
            }
            var relatedProducts = await _dbcontext.Products.Include(p => p.ProductImages).Where(p => p.CategoryId == product.CategoryId && p.Id != product.Id).Take(5).ToListAsync();
            var vm = new ProductDetailsVM
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                OldPrice = product.OldPrice,
                StockCount = product.StockCount,
                // Əsas şəkil Home-da göstərilən yoldan gələcək
                Image = mainImage,
                //Qalan şəkillər ProductImages-dən gələcək
                Images = images,
                Thumbnails = thumbnails,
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
                Reviews = new List<ReviewVM>
        {
            new ReviewVM
            {
                Name = "Joe Doe",
                Email = "joe@example.com",
                Comment = "Excellent.",
                Rating = 60,
                Date = DateTime.Now,
                Image = "/assets/images/clients/client-1.jpg"
            },
            new ReviewVM
            {
                Name = "Jane Doe",
                Email = "jane@example.com",
                Comment = "Could be better.",
                Rating = 50,
                Date = DateTime.Now,
                Image = "/assets/images/clients/client-3.jpg"
            }
        },
                RelatedProducts = relatedProducts
            };
            return View(vm);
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