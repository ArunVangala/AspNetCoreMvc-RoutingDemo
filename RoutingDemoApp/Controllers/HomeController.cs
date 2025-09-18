using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RoutingDemoApp.Models;

namespace RoutingDemoApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        public IActionResult Index() => View();

        public IActionResult About() => View();

    }
}
