using Microsoft.AspNetCore.Mvc;

namespace PlummWebApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Message = "Hello from GitHub + Jenkins + Azure CI/CD!";
            ViewData["Title"] = "Home";
            return View();
        }
    }
}
