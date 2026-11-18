using LavazemArayeshi.Data;
using LavazemArayeshi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LavazemArayeshi.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AboutUsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AboutUsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/AboutUs
        public async Task<IActionResult> Index()
        {
            var items = await _context.AboutUsList.ToListAsync();
            return View(items);
        }

        // GET: Admin/AboutUs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/AboutUs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AboutUs model)
        {
            if (ModelState.IsValid)
            {
                _context.AboutUsList.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "اطلاعات درباره ما اضافه شد.";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Admin/AboutUs/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _context.AboutUsList.FindAsync(id);
            if (model == null)
                return NotFound();
            return View(model);
        }

        // POST: Admin/AboutUs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AboutUs model)
        {
            if (id != model.AboutUsId)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.AboutUsList.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "اطلاعات درباره ما ویرایش شد.";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Admin/AboutUs/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var model = await _context.AboutUsList.FindAsync(id);
            if (model == null)
                return NotFound();
            return View(model);
        }

        // POST: Admin/AboutUs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var model = await _context.AboutUsList.FindAsync(id);
            if (model != null)
            {
                _context.AboutUsList.Remove(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "رکورد حذف شد.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
