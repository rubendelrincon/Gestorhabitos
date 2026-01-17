using System.Diagnostics;
using Gestorhabitos.Models;
using Microsoft.AspNetCore.Mvc;

namespace Gestorhabitos.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            // Si el usuario está autenticado, redirigir a Hábitos
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Habitos");
            }
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
