using Give_AID.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Give_AID.Controllers
{
    public class GalleryController : Controller
    {
        private readonly AppDbContext _db;
        public GalleryController(AppDbContext db) { _db = db; }

        public async Task<IActionResult> Index()
        {
            var items = await _db.GalleryItems.OrderByDescending(g => g.UploadedAt).ToListAsync();
            return View(items);
        }
    }
}
