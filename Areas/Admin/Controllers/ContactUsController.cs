using LavazemArayeshi.Data;
using LavazemArayeshi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LavazemArayeshi.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ContactUsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactUsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/ContactUs
        public async Task<IActionResult> Index()
        {
            var items = await _context.ContactUsList.ToListAsync();
            return View(items);
        }

        // GET: Admin/ContactUs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/ContactUs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ContactUs model)
        {
            if (ModelState.IsValid)
            {
                _context.ContactUsList.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "اطلاعات تماس با ما اضافه شد.";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Admin/ContactUs/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _context.ContactUsList.FindAsync(id);
            if (model == null)
                return NotFound();
            return View(model);
        }

        // POST: Admin/ContactUs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ContactUs model)
        {
            if (id != model.ContactId)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.ContactUsList.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "اطلاعات تماس با ما ویرایش شد.";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Admin/ContactUs/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var model = await _context.ContactUsList.FindAsync(id);
            if (model == null)
                return NotFound();
            return View(model);
        }

        // POST: Admin/ContactUs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var model = await _context.ContactUsList.FindAsync(id);
            if (model != null)
            {
                _context.ContactUsList.Remove(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "رکورد حذف شد.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
