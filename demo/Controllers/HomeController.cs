using Microsoft.AspNetCore.Mvc;

namespace demo.Controllers
{
    public class HomeController : Controller
    {
        // View : HTNL page -
        // Razor page : HTML + C#
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult AboutUs()
        {
            return View();
        }
        public IActionResult ContantUs()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }
    }
}
