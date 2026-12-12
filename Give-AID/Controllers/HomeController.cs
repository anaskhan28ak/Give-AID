using Microsoft.AspNetCore.Mvc;

namespace Give_AID.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();

        public IActionResult About() => View();

        public IActionResult AboutDetail() => View();

        public IActionResult Contact() => View();

        public IActionResult Help() => View();

        public IActionResult PageNotFound() => View();

        public IActionResult ServerError() => View();
    }
}
