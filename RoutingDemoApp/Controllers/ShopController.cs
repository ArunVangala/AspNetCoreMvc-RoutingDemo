using Microsoft.AspNetCore.Mvc;

namespace RoutingDemoApp.Controllers
{
    public class ShopController : Controller
    {
        public IActionResult Details(string category, int? id)
        {
            return Content($"Shop Category: {category}, Product ID: {id}");
        }
    }
}
