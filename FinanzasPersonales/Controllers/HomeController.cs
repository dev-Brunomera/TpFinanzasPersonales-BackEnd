using System.Diagnostics;
using FinanzasPersonales.Models;
using FinanzasPersonales.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinanzasPersonales.Controllers
{
    // Pantalla de inicio: muestra un resumen de los gastos
    public class HomeController : Controller
    {
        private readonly IGastoService _gastoService;

        public HomeController(IGastoService gastoService)
        {
            _gastoService = gastoService;
        }

        public async Task<IActionResult> Index()
        {
            var resumen = await _gastoService.ObtenerResumenAsync();
            return View(resumen);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
