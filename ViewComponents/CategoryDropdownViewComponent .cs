using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Yeni_Porto_Demo.Models;

namespace Yeni_Porto_Demo.ViewComponents
{
    public class CategoryDropdownViewComponent : ViewComponent
    {
        private readonly MyDbContext _dbContext;

        public CategoryDropdownViewComponent(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _dbContext.Categories.OrderBy(c => c.Name).ToListAsync();
            return View(categories);
        }
    }
}