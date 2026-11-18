using LavazemArayeshi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LavazemArayeshi.Controllers
{
    public class ContactUsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactUsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /ContactUs
        public async Task<IActionResult> Index()
        {
            var contact = await _context.ContactUsList.FirstOrDefaultAsync();
            return View(contact);
        }
    }
}
