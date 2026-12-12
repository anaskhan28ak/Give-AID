using Microsoft.AspNetCore.Mvc;

namespace Give_AID.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountController : Controller
    {
        public IActionResult Login() => View();
    }
}
