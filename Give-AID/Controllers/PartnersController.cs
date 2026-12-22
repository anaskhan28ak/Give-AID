using Give_AID.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Give_AID.Controllers
{
    public class PartnersController : Controller
    {
        private readonly AppDbContext _db;
        public PartnersController(AppDbContext db) { _db = db; }

        public async Task<IActionResult> Index()
        {
            var partners = await _db.Partners.Where(p => p.IsActive).OrderBy(p => p.DisplayOrder).ToListAsync();
            return View(partners);
        }
    }
}
