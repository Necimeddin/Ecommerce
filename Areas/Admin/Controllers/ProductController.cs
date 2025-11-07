using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Yeni_Porto_Demo.Extensions;
using Yeni_Porto_Demo.Models;

namespace Yeni_Porto_Demo.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly MyDbContext _dbContext;
        private readonly IWebHostEnvironment _env;

        public ProductController(MyDbContext dbContext, IWebHostEnvironment env)
        {
            _dbContext = dbContext;
            _env = env;
        }
        public IActionResult Index()
        {
            var products = _dbContext.Products.Include(p => p.Category).ToList();
            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = _dbContext.Categories.ToList();
            return View(new Product());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            ViewBag.Categories = _dbContext.Categories.ToList();
            if (!ModelState.IsValid)
            {
                if (product.Photo == null)
                {
                    ModelState.AddModelError("Photo", "Əsas şəkil seçilməlidir.");
                    return View(product);
                }
            }
            if (product.Photo == null || !product.Photo.IsImage())
            {
                ModelState.AddModelError("Photo", "Əsas şəkilin formatı düzgün deyil.");
                return View(product);
            }
            string mainFolder = "assets/images/demoes/demo1/products";
            product.Image = await product.Photo.SaveAsync(_env.WebRootPath, mainFolder);
            if (product.Photos != null && product.Photos.Count > 0)
            {
                product.ProductImages = new List<ProductImage>();

                foreach (var photo in product.Photos)
                {
                    if (photo != null && photo.IsImage())
                    {
                        string fileName = await photo.SaveAsync(_env.WebRootPath, mainFolder);
                        product.ProductImages.Add(new ProductImage
                        {
                            ImageUrl = fileName
                        });
                    }
                }
            }
            await _dbContext.Products.AddAsync(product);
            await _dbContext.SaveChangesAsync();
            return Redirect("/Admin/Product/Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = _dbContext.Products.Include(p => p.Category).Include(p => p.ProductImages).FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();
            ViewBag.Categories = _dbContext.Categories.ToList();
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Product product)
        {
            ViewBag.Categories = _dbContext.Categories.ToList();
            var existProduct = _dbContext.Products.Include(p => p.ProductImages).FirstOrDefault(p => p.Id == product.Id);
            if (existProduct == null) return NotFound();
            if (!ModelState.IsValid) return View(existProduct);
            //Əsas şəkli dəyişmək
            if (product.Photo != null && product.Photo.IsImage())
            {
                string folder = "assets/images/demoes/demo1/products";
                string newFile = await product.Photo.SaveAsync(_env.WebRootPath, folder);
                if (!string.IsNullOrEmpty(existProduct.Image))
                {
                    string oldPath = Path.Combine(_env.WebRootPath, folder, existProduct.Image);
                    if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                }
                existProduct.Image = newFile;
            }
            //Əlavə şəkillər əlavə etmək
            if (product.Photos != null && product.Photos.Count > 0)
            {
                string folder = "assets/images/demoes/demo1/products";
                foreach (var photo in product.Photos)
                {
                    if (photo != null && photo.IsImage())
                    {
                        string fileName = await photo.SaveAsync(_env.WebRootPath, folder);
                        existProduct.ProductImages.Add(new ProductImage
                        {
                            ImageUrl = fileName
                        });
                    }
                }
            }
            existProduct.Name = product.Name;
            existProduct.Description = product.Description;
            existProduct.Price = product.Price;
            existProduct.OldPrice = product.OldPrice;
            existProduct.StockCount = product.StockCount;
            existProduct.IsHot = product.IsHot;
            existProduct.IsSale = product.IsSale;
            existProduct.CategoryId = product.CategoryId;
            await _dbContext.SaveChangesAsync();
            return Redirect("/Admin/Product/Index");
        }

        [HttpGet]
        public async Task<IActionResult> DeleteImage(int id)
        {
            var image = await _dbContext.ProductImages.FindAsync(id);
            if (image == null) return NotFound();
            string folder = "assets/images/demoes/demo1/products";
            string path = Path.Combine(_env.WebRootPath, folder, image.ImageUrl);
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            _dbContext.ProductImages.Remove(image);
            await _dbContext.SaveChangesAsync();
            return RedirectToAction("Edit", new { id = image.ProductId });
        }
    }
}