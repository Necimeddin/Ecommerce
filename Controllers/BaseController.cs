using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using Yeni_Porto_Demo.Extensions;
using Yeni_Porto_Demo.Models;
using Yeni_Porto_Demo.ViewModels;

namespace Yeni_Porto_Demo.Controllers
{
    public class BaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>("Basket");
            ViewBag.BasketCount = basket?.Sum(x => x.Quantity) ?? 0;
            if (User.Identity.IsAuthenticated)
            {
                var wishlistStr = Request.Cookies["Wishlist"];
                int wishlistCount = 0;
                if (!string.IsNullOrEmpty(wishlistStr))
                {
                    try
                    {
                        var wishlist = JsonConvert.DeserializeObject<List<WishlistItemVM>>(wishlistStr);
                        wishlistCount = wishlist?.Count ?? 0;
                    }
                    catch
                    {
                        wishlistCount = 0;
                    }
                }
                ViewBag.WishlistCount = wishlistCount;
            }
            else
            {
                ViewBag.WishlistCount = null;
            }
            base.OnActionExecuting(context);
        }
    }
}