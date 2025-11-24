using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Yeni_Porto_Demo.Models;

namespace Yeni_Porto_Demo.Services
{
    public class SliderService
    {
        private readonly MyDbContext _db;
        private readonly IWebHostEnvironment _env;
        public SliderService(MyDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public async Task<List<Slider>> GetAllAsync()
        {
            return await _db.Sliders.ToListAsync();
        }

        public async Task<Slider> GetByIdAsync(int id)
        {
            return await _db.Sliders.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Slider> CreateAsync(Slider slider)
        {
            if (slider.Photo != null)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(slider.Photo.FileName);
                string path = Path.Combine(_env.WebRootPath, "uploads", fileName);
                using (FileStream fs = new FileStream(path, FileMode.Create))
                {
                    await slider.Photo.CopyToAsync(fs);
                }
                slider.Image = fileName;
            }
            await _db.Sliders.AddAsync(slider);
            await _db.SaveChangesAsync();
            return slider;
        }

        public async Task<Slider> UpdateAsync(int id, Slider slider)
        {
            var exist = await _db.Sliders.FindAsync(id);
            if (exist == null) return null;
            exist.TrendWord = slider.TrendWord;
            exist.Price = slider.Price;
            exist.DisCount = slider.DisCount; 
            if (slider.Photo != null)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(slider.Photo.FileName);
                string path = Path.Combine(_env.WebRootPath, "uploads", fileName);

                using (FileStream fs = new FileStream(path, FileMode.Create))
                {
                    await slider.Photo.CopyToAsync(fs);
                }
                exist.Image = fileName;
            }
            await _db.SaveChangesAsync();
            return exist;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _db.Sliders.FindAsync(id);
            if (existing == null) return false;
            _db.Sliders.Remove(existing);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}