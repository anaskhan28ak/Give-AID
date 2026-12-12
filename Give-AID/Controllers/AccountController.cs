using Microsoft.AspNetCore.Mvc;

namespace Give_AID.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login() => View();

        public IActionResult Register() => View();

        public IActionResult Dashboard() => View();

        public IActionResult EditProfile() => View();

        public IActionResult Invite() => View();
    }
}
