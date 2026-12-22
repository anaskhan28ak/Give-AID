using Give_AID.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Give_AID.Controllers
{
    public class EventsController : Controller
    {
        private readonly AppDbContext _db;
        public EventsController(AppDbContext db) { _db = db; }

        public async Task<IActionResult> Index()
        {
            var list = await _db.Events.Include(e => e.Ngo).OrderBy(e => e.EventDate).ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var e = await _db.Events.Include(x => x.Ngo).FirstOrDefaultAsync(x => x.EventId == id);
            if (e == null) return NotFound();

            ViewBag.Related = await _db.Events.Include(x => x.Ngo)
                .Where(x => x.EventId != id)
                .OrderBy(x => x.EventDate)
                .Take(2)
                .ToListAsync();
            return View(e);
        }
    }
}
