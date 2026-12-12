using Microsoft.AspNetCore.Mvc;

namespace Give_AID.Controllers
{
    public class DonationController : Controller
    {
        public IActionResult Donate() => View();

        public IActionResult Payment() => View();

        public IActionResult Success() => View();
    }
}
