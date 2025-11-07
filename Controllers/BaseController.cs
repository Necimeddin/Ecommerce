using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Collections.Generic;
using System.Linq;
using Yeni_Porto_Demo.Extensions;
using Yeni_Porto_Demo.Models;

namespace Yeni_Porto_Demo.Controllers
{
    //Hər səhifədə səbət sayını göstərmək üçün baza controller
    public class BaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>("Basket");
            ViewBag.BasketCount = basket?.Sum(x => x.Quantity) ?? 0;

            base.OnActionExecuting(context);
        }
    }
}