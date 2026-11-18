using LavazemArayeshi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LavazemArayeshi.ViewComponents
{
    // این کامپوننت لیست دسته بندی ها را برای منوی سایت در هر صفحه ای فراهم می کند
    public class CategoryMenuViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public CategoryMenuViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _context.Categories.OrderBy(c => c.CategoryTitle).ToListAsync();
            return View(categories);
        }
    }
}
