using Microsoft.AspNetCore.Mvc;

namespace Give_AID.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CausesController : Controller
    {
        public IActionResult Index() => View();
    }
}
