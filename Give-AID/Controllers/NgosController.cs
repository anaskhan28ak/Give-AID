using Give_AID.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Give_AID.Controllers
{
    public class NgosController : Controller
    {
        private readonly AppDbContext _db;

        // ASP.NET gives us the database object automatically (Dependency Injection)
        public NgosController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var ngos = await _db.Ngos
                .Include(n => n.Causes)       // load each NGO's causes
                .Include(n => n.Campaigns)    // load each NGO's campaigns (goal / raised)
                .Where(n => n.IsVerified)
                .OrderBy(n => n.Name)
                .ToListAsync();

            return View(ngos);                // send the list to the view
        }
    }
}