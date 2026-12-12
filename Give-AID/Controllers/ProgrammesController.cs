using Microsoft.AspNetCore.Mvc;

namespace Give_AID.Controllers
{
    public class ProgrammesController : Controller
    {
        public IActionResult Index() => View();

        public IActionResult Details() => View();
    }
}
