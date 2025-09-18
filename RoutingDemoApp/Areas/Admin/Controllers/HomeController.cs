using Microsoft.AspNetCore.Mvc;

namespace RoutingDemoApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return Content("Welcome to the Admin Dashboard!");
        }
    }
}
