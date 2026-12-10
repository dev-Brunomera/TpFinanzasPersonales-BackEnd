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
    }
}
