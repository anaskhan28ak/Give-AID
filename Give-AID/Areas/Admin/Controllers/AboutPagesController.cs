using Microsoft.AspNetCore.Mvc;

namespace Give_AID.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AboutPagesController : Controller
    {
        public IActionResult Index() => View();

        public IActionResult Edit() => View();
    }
}
