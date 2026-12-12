using Microsoft.AspNetCore.Mvc;

namespace Give_AID.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class NgosController : Controller
    {
        public IActionResult Index() => View();

        public IActionResult Create() => View();
    }
}
