using Microsoft.AspNetCore.Mvc;

namespace Give_AID.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProgrammesController : Controller
    {
        public IActionResult Index() => View();

        public IActionResult Create() => View();
    }
}
