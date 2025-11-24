using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Yeni_Porto_Demo.Models;

namespace Yeni_Porto_Demo.Services
{
    public class ProductService
    {
        private readonly MyDbContext _db;
        private readonly IWebHostEnvironment _env;

        public ProductService(MyDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _db.Products.Include(p => p.Category).Include(p => p.ProductImages).ToListAsync();
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            return await _db.Products.Include(p => p.Category).Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Product> CreateAsync(Product product)
        {
            if (product.Photo != null) product.Image = await SaveFileAsync(product.Photo);
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
            if (product.Photos != null)
            {
                foreach (var file in product.Photos)
                {
                    var url = await SaveFileAsync(file);
                    _db.ProductImages.Add(new ProductImage
                    {
                        ProductId = product.Id,
                        ImageUrl = url
                    });
                }
                await _db.SaveChangesAsync();
            }
            return product;
        }

        public async Task<bool> UpdateAsync(Product product)
        {
            var exist = await _db.Products.Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.Id == product.Id);
            if (exist == null) return false;
            exist.Name = product.Name;
            exist.Description = product.Description;
            exist.Price = product.Price;
            exist.OldPrice = product.OldPrice;
            exist.StockCount = product.StockCount;
            exist.IsHot = product.IsHot;
            exist.IsSale = product.IsSale;
            exist.DiscountPercent = product.DiscountPercent;
            exist.IsFeatured = product.IsFeatured;
            exist.Rating = product.Rating;
            exist.IsTopRated = product.IsTopRated;
            exist.IsBestSelling = product.IsBestSelling;
            exist.CategoryId = product.CategoryId;
            if (product.Photo != null) exist.Image = await SaveFileAsync(product.Photo);
            if (product.Photos != null)
            {
                foreach (var file in product.Photos)
                {
                    var url = await SaveFileAsync(file);
                    _db.ProductImages.Add(new ProductImage
                    {
                        ProductId = exist.Id,
                        ImageUrl = url
                    });
                }
            }
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var exist = await _db.Products.Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.Id == id);
            if (exist == null) return false;
            // Serverdən şəkilləri sil
            foreach (var img in exist.ProductImages)
            {
                var path = Path.Combine(_env.WebRootPath, img.ImageUrl.TrimStart('/'));
                if (File.Exists(path))
                    File.Delete(path);
            }
            _db.Products.Remove(exist);
            await _db.SaveChangesAsync();
            return true;
        }

        private async Task<string> SaveFileAsync(IFormFile file)
        {
            var uploads = Path.Combine(_env.WebRootPath, "uploads");
            if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var path = Path.Combine(uploads, fileName);
            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            return "/uploads/" + fileName;
        }
    }
}