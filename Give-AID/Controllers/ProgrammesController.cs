using Give_AID.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Give_AID.Controllers
{
    public class ProgrammesController : Controller
    {
        private readonly AppDbContext _db;
        public ProgrammesController(AppDbContext db) { _db = db; }

        public async Task<IActionResult> Index()
        {
            var list = await _db.Programmes.Include(p => p.Ngo).OrderBy(p => p.StartDate).ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var p = await _db.Programmes.Include(x => x.Ngo).FirstOrDefaultAsync(x => x.ProgrammeId == id);
            if (p == null) return NotFound();
            return View(p);
        }
    }
}
