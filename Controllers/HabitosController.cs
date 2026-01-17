using Gestorhabitos.Models.DTOs;
using Gestorhabitos.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Gestorhabitos.Controllers
{
    /// <summary>
    /// Controlador para la gestión de hábitos
    /// </summary>
    [Authorize]
    public class HabitosController : Controller
    {
        private readonly IHabitoService _habitoService;
        private readonly ILogger<HabitosController> _logger;

        public HabitosController(IHabitoService habitoService, ILogger<HabitosController> logger)
        {
            _habitoService = habitoService;
            _logger = logger;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        // GET: Habitos
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            var habitos = await _habitoService.GetHabitosByUserAsync(userId);
            return View(habitos);
        }

        // GET: Habitos/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var userId = GetUserId();
            var habito = await _habitoService.GetHabitoByIdAsync(id, userId);

            if (habito == null)
            {
                return NotFound();
            }

            return View(habito);
        }

        // GET: Habitos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Habitos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CrearHabitoDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                var userId = GetUserId();
                await _habitoService.CreateHabitoAsync(dto, userId);
                TempData["SuccessMessage"] = "Hábito creado exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear hábito");
                ModelState.AddModelError(string.Empty, "Error al crear el hábito.");
                return View(dto);
            }
        }

        // GET: Habitos/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var userId = GetUserId();
            var habito = await _habitoService.GetHabitoByIdAsync(id, userId);

            if (habito == null)
            {
                return NotFound();
            }

            var dto = new EditarHabitoDTO
            {
                HabitoId = habito.HabitoId,
                Nombre = habito.Nombre,
                Descripcion = habito.Descripcion,
                Frecuencia = habito.Frecuencia,
                Activo = habito.Activo
            };

            return View(dto);
        }

        // POST: Habitos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditarHabitoDTO dto)
        {
            if (id != dto.HabitoId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                var userId = GetUserId();
                var result = await _habitoService.UpdateHabitoAsync(dto, userId);

                if (!result)
                {
                    return NotFound();
                }

                TempData["SuccessMessage"] = "Hábito actualizado exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar hábito");
                ModelState.AddModelError(string.Empty, "Error al actualizar el hábito.");
                return View(dto);
            }
        }

        // GET: Habitos/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserId();
            var habito = await _habitoService.GetHabitoByIdAsync(id, userId);

            if (habito == null)
            {
                return NotFound();
            }

            return View(habito);
        }

        // POST: Habitos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var userId = GetUserId();
                var result = await _habitoService.DeleteHabitoAsync(id, userId);

                if (!result)
                {
                    return NotFound();
                }

                TempData["SuccessMessage"] = "Hábito eliminado exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar hábito");
                TempData["ErrorMessage"] = "Error al eliminar el hábito.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
