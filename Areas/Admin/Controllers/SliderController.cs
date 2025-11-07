using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using Yeni_Porto_Demo.Extensions;
using Yeni_Porto_Demo.Models;

namespace Yeni_Porto_Demo.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {
        private readonly MyDbContext _dbContext;
        private readonly IWebHostEnvironment _env;
        public SliderController(MyDbContext dbContext, IWebHostEnvironment env)
        {
            _dbContext = dbContext;
            _env = env;
        }
        public IActionResult Index()
        {
            var sliders = _dbContext.Sliders.ToList();
            return View(sliders);
        }

        [HttpGet]
        public IActionResult Create()
        {
            Slider slider = new Slider();
            return View(slider);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Slider slider)
        {
            if (!ModelState.IsValid && slider.Photo == null)
            {
                ModelState.AddModelError("Photo", "Sekili bos gondermeyin");
                return View();
            }

            if (slider.Photo != null)
            {
                if (!slider.Photo.IsImage())
                {
                    ModelState.AddModelError("Photo", "Sekilin formati dogru deyil");
                    return View(slider);
                }
                string folder = @"assets\images\demoes\demo1\slider";
                slider.Image = await slider.Photo.SaveAsync(_env.WebRootPath, folder);
            }

            await _dbContext.Sliders.AddAsync(slider);
            await _dbContext.SaveChangesAsync();
            return Redirect("/Admin/Slider/Index");
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            Slider slider = await _dbContext.Sliders.FindAsync(id);
            if (slider == null) return NotFound();
            if (!string.IsNullOrEmpty(slider.Image))
            {
                string folder = @"assets\images\demoes\demo1\slider";
                FileExtension.Delete(_env.WebRootPath, folder, slider.Image);
            }
            _dbContext.Sliders.Remove(slider);
            await _dbContext.SaveChangesAsync();
            return Redirect("/Admin/Slider/Index");
        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            Slider slider = _dbContext.Sliders.Find(id);
            if (slider == null) return NotFound();
            return View(slider);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Slider slider)
        {
            if (!ModelState.IsValid) return View(slider);
            var sliderDb = _dbContext.Sliders.Find(slider.Id);
            if (slider.Photo != null)
            {
                if (!slider.Photo.IsImage())
                {
                    ModelState.AddModelError("Photo", "Şəklin formatı düzgün deyil");
                    return View(slider);
                }
                try
                {
                    string folder = @"assets\images\demoes\demo1\slider";
                    var newImg = await slider.Photo.SaveAsync(_env.WebRootPath, folder);

                    if (!string.IsNullOrEmpty(sliderDb.Image))
                        FileExtension.Delete(_env.WebRootPath, folder, sliderDb.Image);

                    sliderDb.Image = newImg;
                }
                catch (Exception e)
                {
                    ModelState.AddModelError("", "Unexpected error happen while save img");
                    return View();
                }
            }
            sliderDb.Price = slider.Price;
            sliderDb.TrendWord = slider.TrendWord;
            sliderDb.DisCount = slider.DisCount;

            await _dbContext.SaveChangesAsync();
            return Redirect("/Admin/Slider/Index");
        }
    }
}