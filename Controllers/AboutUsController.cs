using LavazemArayeshi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LavazemArayeshi.Controllers
{
    public class AboutUsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AboutUsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /AboutUs
        public async Task<IActionResult> Index()
        {
            var about = await _context.AboutUsList.FirstOrDefaultAsync();
            return View(about);
        }
    }
}
