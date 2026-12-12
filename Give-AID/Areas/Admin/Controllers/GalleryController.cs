using Microsoft.AspNetCore.Mvc;

namespace Give_AID.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class GalleryController : Controller
    {
        public IActionResult Index() => View();
    }
}
