using LavazemArayeshi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LavazemArayeshi.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CommentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CommentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Comment
        public async Task<IActionResult> Index()
        {
            var comments = await _context.Comments
                .Include(c => c.Product)
                .OrderByDescending(c => c.CreateDate)
                .ToListAsync();
            return View(comments);
        }

        // POST: Admin/Comment/Confirm/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment != null)
            {
                comment.IsConfirmed = true;
                await _context.SaveChangesAsync();
                TempData["Success"] = "دیدگاه تایید شد.";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Comment/Unconfirm/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unconfirm(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment != null)
            {
                comment.IsConfirmed = false;
                await _context.SaveChangesAsync();
                TempData["Success"] = "تایید دیدگاه لغو شد.";
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Comment/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var comment = await _context.Comments
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.CommentId == id);
            if (comment == null)
                return NotFound();
            return View(comment);
        }

        // POST: Admin/Comment/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment != null)
            {
                _context.Comments.Remove(comment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "دیدگاه حذف شد.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
