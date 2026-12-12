using Microsoft.AspNetCore.Mvc;

namespace Give_AID.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class QueriesController : Controller
    {
        public IActionResult Index() => View();

        public IActionResult Reply() => View();
    }
}
