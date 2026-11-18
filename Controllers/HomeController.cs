using LavazemArayeshi.Data;
using LavazemArayeshi.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LavazemArayeshi.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /
        public async Task<IActionResult> Index()
        {
            var vm = new HomeViewModel
            {
                Categories = await _context.Categories.ToListAsync(),
                SliderProducts = await _context.Products
                    .Where(p => p.ShowSlider)
                    .OrderByDescending(p => p.CreateDate)
                    .Take(5)
                    .ToListAsync(),
                MostVisitedProducts = await _context.Products
                    .OrderByDescending(p => p.Visit)
                    .Take(4)
                    .ToListAsync(),
                LatestProducts = await _context.Products
                    .OrderByDescending(p => p.CreateDate)
                    .Take(6)
                    .ToListAsync()
            };

            return View(vm);
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
