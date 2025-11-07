using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using Yeni_Porto_Demo.Extensions;
using Yeni_Porto_Demo.Models;

namespace Yeni_Porto_Demo.Controllers
{
    public class BasketController : BaseController
    {
        private readonly MyDbContext _dbContext;

        public BasketController(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Session-dan səbəti oxuyan helper
        private List<BasketItem> GetBasket()
        {
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>("Basket");
            return basket ?? new List<BasketItem>();
        }

        public IActionResult Index()
        {
            var basketItems = GetBasket();
            return View(basketItems);
        }

        [HttpPost]
        public IActionResult Add(int productId, string name, decimal price, string image, int quantity)
        {
            var product = _dbContext.Products.FirstOrDefault(p => p.Id == productId);
            if (product == null)
            {
                return Json(new { success = false, message = "Məhsul tapılmadı!" });
            }
            if (product.StockCount < quantity)
            {
                return Json(new { success = false, message = "Stokda kifayət qədər məhsul yoxdur!" });
            }
            var basketItems = GetBasket();
            var existing = basketItems.FirstOrDefault(x => x.ProductId == productId);

            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                basketItems.Add(new BasketItem
                {
                    ProductId = productId,
                    ProductName = name,
                    Price = price,
                    Image = image,
                    Quantity = quantity
                });
            }

            product.StockCount -= quantity;
            _dbContext.SaveChanges();
            HttpContext.Session.SetObjectAsJson("Basket", basketItems);
            return Json(new
            {
                success = true,
                message = "Məhsul səbətə əlavə edildi!",
                count = basketItems.Sum(x => x.Quantity),
                stockLeft = product.StockCount
            });
        }

        public IActionResult Remove(int id)
        {
            var basketItems = GetBasket();
            var item = basketItems.FirstOrDefault(x => x.ProductId == id);

            if (item != null)
            {
                var product = _dbContext.Products.FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    product.StockCount += item.Quantity;
                    _dbContext.SaveChanges();
                }
                basketItems.Remove(item);
            }
            HttpContext.Session.SetObjectAsJson("Basket", basketItems);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int productId, int newQuantity)
        {
            var basketItems = GetBasket();
            var item = basketItems.FirstOrDefault(x => x.ProductId == productId);
            if (item == null)
            {
                return Json(new { success = false, message = "Məhsul səbətdə tapılmadı." });
            }
            var product = _dbContext.Products.FirstOrDefault(p => p.Id == productId);
            if (product == null)
            {
                return Json(new { success = false, message = "Məhsul databasedə tapılmadı." });
            }
            int difference = newQuantity - item.Quantity;
            if (difference > 0)
            {
                if (product.StockCount < difference)
                {
                    return Json(new { success = false, message = "Stokda kifayət qədər məhsul yoxdur!" });
                }
                product.StockCount -= difference;
            }
            else if (difference < 0)
            {
                product.StockCount += (-difference);
            }
            item.Quantity = newQuantity;
            HttpContext.Session.SetObjectAsJson("Basket", basketItems);
            _dbContext.SaveChanges();
            return Json(new
            {
                success = true,
                message = "Miqdar yeniləndi!",
                newSubtotal = item.Quantity * item.Price,
                total = basketItems.Sum(x => x.Price * x.Quantity),
                stockLeft = product.StockCount
            });
        }
    }
}