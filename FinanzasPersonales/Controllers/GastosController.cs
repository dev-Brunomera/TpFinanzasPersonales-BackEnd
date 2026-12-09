using FinanzasPersonales.DTOs;
using FinanzasPersonales.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FinanzasPersonales.Controllers
{
    // CONTROLLER de Gastos: CRUD completo de gastos
    public class GastosController : Controller
    {
        private readonly IGastoService _gastoService;
        private readonly ICategoriaService _categoriaService;

        public GastosController(IGastoService gastoService, ICategoriaService categoriaService)
        {
            _gastoService = gastoService;
            _categoriaService = categoriaService;
        }

        // GET: /Gastos  o  /Gastos?categoriaId=2  (filtro opcional por categoría)
        public async Task<IActionResult> Index(int? categoriaId)
        {
            var gastos = await _gastoService.ObtenerTodosAsync(categoriaId);

            // Datos extra para la vista: el combo de filtro y el total de lo que se está mostrando
            await CargarCategoriasAsync(categoriaId);
            ViewBag.CategoriaSeleccionada = categoriaId;
            ViewBag.Total = gastos.Sum(g => g.Monto);

            return View(gastos);
        }

        // GET: /Gastos/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var gasto = await _gastoService.ObtenerPorIdAsync(id);
            if (gasto == null)
            {
                return NotFound();
            }
            return View(gasto);
        }

        // GET: /Gastos/Create
        public async Task<IActionResult> Create()
        {
            await CargarCategoriasAsync();
            return View(new GastoDto());
        }

        // POST: /Gastos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GastoDto dto)
        {
            if (!ModelState.IsValid)
            {
                await CargarCategoriasAsync(dto.CategoriaId);
                return View(dto);
            }

            var resultado = await _gastoService.CrearAsync(dto);
            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                await CargarCategoriasAsync(dto.CategoriaId);
                return View(dto);
            }

            TempData["Exito"] = resultado.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        // GET: /Gastos/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var gasto = await _gastoService.ObtenerPorIdAsync(id);
            if (gasto == null)
            {
                return NotFound();
            }

            await CargarCategoriasAsync(gasto.CategoriaId);
            return View(gasto);
        }

        // POST: /Gastos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GastoDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                await CargarCategoriasAsync(dto.CategoriaId);
                return View(dto);
            }

            var resultado = await _gastoService.EditarAsync(dto);
            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                await CargarCategoriasAsync(dto.CategoriaId);
                return View(dto);
            }

            TempData["Exito"] = resultado.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        // GET: /Gastos/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var gasto = await _gastoService.ObtenerPorIdAsync(id);
            if (gasto == null)
            {
                return NotFound();
            }
            return View(gasto);
        }

        // POST: /Gastos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var resultado = await _gastoService.EliminarAsync(id);

            if (resultado.Exito)
            {
                TempData["Exito"] = resultado.Mensaje;
            }
            else
            {
                TempData["Error"] = resultado.Mensaje;
            }

            return RedirectToAction(nameof(Index));
        }

        // Método auxiliar: carga la lista de categorías para el <select> (combo desplegable)
        private async Task CargarCategoriasAsync(int? categoriaSeleccionada = null)
        {
            var categorias = await _categoriaService.ObtenerTodasAsync();
            ViewBag.Categorias = new SelectList(categorias, "Id", "Nombre", categoriaSeleccionada);
        }
    }
}
