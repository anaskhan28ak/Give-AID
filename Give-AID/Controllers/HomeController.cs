using Give_AID.Data;
using Give_AID.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Give_AID.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        public HomeController(AppDbContext db) { _db = db; }

        public async Task<IActionResult> Index()
        {
            var vm = new HomeViewModel
            {
                NgoCount = await _db.Ngos.CountAsync(n => n.IsVerified),
                CauseCount = await _db.Causes.CountAsync(c => c.IsActive),
                DonorCount = await _db.Donations.Select(d => d.DonorEmail).Distinct().CountAsync(),
                TotalRaised = (await _db.Campaigns.SumAsync(c => (decimal?)c.RaisedAmount)) ?? 0,
                Campaigns = await _db.Campaigns
                    .Include(c => c.Cause)
                    .Include(c => c.Ngo)
                    .Where(c => c.IsActive)
                    .OrderBy(c => c.CampaignId)
                    .Take(6)
                    .ToListAsync()
            };
            return View(vm);
        }

        public async Task<IActionResult> About()
        {
            var team = await _db.TeamMembers.OrderBy(t => t.DisplayOrder).ToListAsync();
            return View(team);
        }

        public async Task<IActionResult> AboutDetail(string section = "our-mission")
        {
            var page = await _db.AboutPages.FirstOrDefaultAsync(a => a.Slug == section);
            if (page == null) return NotFound();
            return View(page);
        }

        public async Task<IActionResult> Help()
        {
            var faqs = await _db.Faqs.Where(f => f.IsPublished).OrderBy(f => f.DisplayOrder).ToListAsync();
            return View(faqs);
        }

        public IActionResult Contact() => View();

        public IActionResult PageNotFound() => View();

        public IActionResult ServerError() => View();
    }
}
