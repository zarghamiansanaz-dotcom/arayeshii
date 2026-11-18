using LavazemArayeshi.Data;
using LavazemArayeshi.Models;
using LavazemArayeshi.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LavazemArayeshi.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 6;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Product/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            // افزایش تعداد بازدید
            product.Visit += 1;
            await _context.SaveChangesAsync();

            var vm = new ProductDetailsViewModel
            {
                Product = product,
                Categories = await _context.Categories.ToListAsync(),
                MostVisitedProducts = await _context.Products
                    .OrderByDescending(p => p.Visit)
                    .Take(4)
                    .ToListAsync(),
                Comments = await _context.Comments
                    .Where(c => c.ProductId == id && c.IsConfirmed)
                    .OrderByDescending(c => c.CreateDate)
                    .ToListAsync(),
                NewComment = new Comment { ProductId = id }
            };

            return View(vm);
        }

        // POST: /Product/AddComment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(Comment newComment)
        {
            if (ModelState.IsValid)
            {
                newComment.CreateDate = DateTime.Now;
                newComment.IsConfirmed = false; // نظر تا تایید ادمین نمایش داده نمی شود
                _context.Comments.Add(newComment);
                await _context.SaveChangesAsync();
                TempData["CommentSuccess"] = "دیدگاه شما با موفقیت ثبت شد و پس از تایید مدیر نمایش داده می شود.";
            }
            else
            {
                TempData["CommentError"] = "لطفا تمام فیلدهای دیدگاه را به درستی پر کنید.";
            }

            return RedirectToAction(nameof(Details), new { id = newComment.ProductId });
        }

        // GET: /Product/Archive/5?page=1
        public async Task<IActionResult> Archive(int id, int page = 1)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return NotFound();

            if (page < 1) page = 1;

            var query = _context.Products
                .Where(p => p.CategoryId == id)
                .OrderByDescending(p => p.CreateDate);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);

            var products = await query
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            var vm = new ArchiveViewModel
            {
                Category = category,
                Categories = await _context.Categories.ToListAsync(),
                MostVisitedProducts = await _context.Products
                    .OrderByDescending(p => p.Visit)
                    .Take(4)
                    .ToListAsync(),
                Products = products,
                CurrentPage = page,
                TotalPages = totalPages == 0 ? 1 : totalPages
            };

            return View(vm);
        }

        // GET: /Product/Search?q=...
        public async Task<IActionResult> Search(string q)
        {
            var products = string.IsNullOrWhiteSpace(q)
                ? new List<Product>()
                : await _context.Products
                    .Where(p => p.Title.Contains(q) || p.ShortDescription.Contains(q))
                    .OrderByDescending(p => p.CreateDate)
                    .ToListAsync();

            var vm = new ArchiveViewModel
            {
                Category = new Category { CategoryTitle = $"نتایج جستجو برای «{q}»" },
                Categories = await _context.Categories.ToListAsync(),
                MostVisitedProducts = await _context.Products
                    .OrderByDescending(p => p.Visit)
                    .Take(4)
                    .ToListAsync(),
                Products = products,
                CurrentPage = 1,
                TotalPages = 1
            };

            return View("Archive", vm);
        }
    }
}
