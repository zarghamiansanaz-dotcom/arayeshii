using LavazemArayeshi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LavazemArayeshi.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Admin/Home/Index  ->  داشبورد مدیریت
        public async Task<IActionResult> Index()
        {
            ViewBag.CategoryCount = await _context.Categories.CountAsync();
            ViewBag.ProductCount = await _context.Products.CountAsync();
            ViewBag.CommentCount = await _context.Comments.CountAsync();
            ViewBag.UnconfirmedCommentCount = await _context.Comments.CountAsync(c => !c.IsConfirmed);
            return View();
        }
    }
}
