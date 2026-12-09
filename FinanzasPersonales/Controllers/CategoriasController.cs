using FinanzasPersonales.DTOs;
using FinanzasPersonales.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinanzasPersonales.Controllers
{
    // CONTROLLER: recibe las peticiones del navegador, llama al Service y devuelve una Vista.
    // No tiene lógica de negocio ni accede a la base de datos (eso es trabajo del Service y del Repository).
    public class CategoriasController : Controller
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        // GET: /Categorias  -> LISTAR (la "R" de CRUD: Read)
        public async Task<IActionResult> Index()
        {
            var categorias = await _categoriaService.ObtenerTodasAsync();
            return View(categorias);
        }

        // GET: /Categorias/Details/5  -> VER DETALLE
        public async Task<IActionResult> Details(int id)
        {
            var categoria = await _categoriaService.ObtenerPorIdAsync(id);
            if (categoria == null)
            {
                return NotFound();
            }
            return View(categoria);
        }

        // GET: /Categorias/Create  -> muestra el formulario vacío
        public IActionResult Create()
        {
            return View(new CategoriaDto());
        }

        // POST: /Categorias/Create  -> CREAR (la "C" de CRUD)
        [HttpPost]
        [ValidateAntiForgeryToken] // protege contra ataques CSRF
        public async Task<IActionResult> Create(CategoriaDto dto)
        {
            // 1) Validaciones de los Data Annotations del DTO
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            // 2) Reglas de negocio (en el Service)
            var resultado = await _categoriaService.CrearAsync(dto);
            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                return View(dto);
            }

            TempData["Exito"] = resultado.Mensaje; // mensaje que se muestra una sola vez
            return RedirectToAction(nameof(Index));
        }

        // GET: /Categorias/Edit/5  -> muestra el formulario con los datos cargados
        public async Task<IActionResult> Edit(int id)
        {
            var categoria = await _categoriaService.ObtenerPorIdAsync(id);
            if (categoria == null)
            {
                return NotFound();
            }
            return View(categoria);
        }

        // POST: /Categorias/Edit/5  -> EDITAR (la "U" de CRUD: Update)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoriaDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var resultado = await _categoriaService.EditarAsync(dto);
            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                return View(dto);
            }

            TempData["Exito"] = resultado.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        // GET: /Categorias/Delete/5  -> pantalla de confirmación
        public async Task<IActionResult> Delete(int id)
        {
            var categoria = await _categoriaService.ObtenerPorIdAsync(id);
            if (categoria == null)
            {
                return NotFound();
            }
            return View(categoria);
        }

        // POST: /Categorias/Delete/5  -> ELIMINAR (la "D" de CRUD)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var resultado = await _categoriaService.EliminarAsync(id);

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
    }
}
