using Microsoft.AspNetCore.Mvc;

namespace Give_AID.Controllers
{
    public class EventsController : Controller
    {
        public IActionResult Index() => View();

        public IActionResult Details() => View();
    }
}
