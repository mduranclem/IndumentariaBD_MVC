using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using IndumentariaBD_MVC.Models;
using Microsoft.AspNetCore.Authorization; // ¡AÑADE ESTE USING!

namespace IndumentariaBD_MVC.Controllers
{
    // ¡AÑADE ESTE ATRIBUTO!
    // Esto protege TODA la página. Nadie puede verla sin iniciar sesión.
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // ¡MODIFICA ESTA FUNCIÓN!
        // Ahora, si un usuario logueado llega aquí,
        // lo redirigimos al verdadero panel de control.
        public IActionResult Index()
        {
            // Redirige automáticamente al Dashboard (el nuestro)
            return RedirectToAction("Index", "Dashboard");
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