using Microsoft.AspNetCore.Mvc;

namespace RoutingDemoApp.Controllers
{
    public class BlogController : Controller
    {
        public IActionResult Post(int year, int month, string slug)
        {
            return Content($"Blog Post → {year}/{month} → {slug}");
        }
    }
}
