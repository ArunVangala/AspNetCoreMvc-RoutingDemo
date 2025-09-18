using Microsoft.AspNetCore.Mvc;
using RoutingDemoApp.Models;

namespace RoutingDemoApp.Controllers
{
    [Route("products")]
    public class ProductsController : Controller
    {
        [HttpGet("")]
        public IActionResult Index() => Content("Product list goes here!");

        [HttpGet("{id:int}")]
        public IActionResult Details(int id)
        {
            var product = new Product { Id = id, Name = "Laptop", Price = 55000 };
            return View(product);
        }

        [HttpGet("category/{name:alpha}")]
        public IActionResult ByCategory(string name) =>
            Content($"Products in category: {name}");
    }
}
