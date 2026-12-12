using Microsoft.AspNetCore.Mvc;

namespace Give_AID.Controllers
{
    public class QueryController : Controller
    {
        public IActionResult Index() => View();

        public IActionResult Reply() => View();
    }
}
