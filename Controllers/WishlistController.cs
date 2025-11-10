using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using Yeni_Porto_Demo.Models;
using Yeni_Porto_Demo.ViewModels;

namespace Yeni_Porto_Demo.Controllers
{
    public class WishlistController : Controller
    {
        private readonly MyDbContext _dbcontext;

        public WishlistController(MyDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        private List<WishlistItemVM> GetWishlist()
        {
            var wishlistStr = Request.Cookies["Wishlist"];
            return string.IsNullOrEmpty(wishlistStr)
                ? new List<WishlistItemVM>()
                : JsonConvert.DeserializeObject<List<WishlistItemVM>>(wishlistStr);
        }
        private void SaveWishlist(List<WishlistItemVM> wishlist)
        {
            var options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(10)
            };
            var json = JsonConvert.SerializeObject(wishlist);
            Response.Cookies.Append("Wishlist", json, options);
        }

        [HttpPost]
        public IActionResult Add(int productId)
        {
            var wishlist = GetWishlist();
            var existing = wishlist.FirstOrDefault(w => w.ProductId == productId);
            if (existing == null)
            {
                var product = _dbcontext.Products.Find(productId);
                if (product == null) return NotFound();
                wishlist.Add(new WishlistItemVM
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    Image = product.Image
                });
                SaveWishlist(wishlist);
            }
            return Json(new { success = true, count = wishlist.Count });
        }

        public IActionResult Index()
        {
            var wishlist = GetWishlist();
            return View(wishlist);
        }

        [HttpPost]
        public IActionResult Remove(int productId)
        {
            var wishlist = GetWishlist();
            var item = wishlist.FirstOrDefault(w => w.ProductId == productId);
            if (item != null)
            {
                wishlist.Remove(item);
                SaveWishlist(wishlist);
            }
            return RedirectToAction("Index");
        }
    }
}