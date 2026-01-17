using Gestorhabitos.Models.DTOs;
using Gestorhabitos.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Gestorhabitos.Controllers
{
    /// <summary>
    /// Controlador para la gestión de registros de cumplimiento
    /// </summary>
    [Authorize]
    public class RegistrosController : Controller
    {
        private readonly IRegistroService _registroService;
        private readonly IHabitoService _habitoService;
        private readonly ILogger<RegistrosController> _logger;

        public RegistrosController(
            IRegistroService registroService,
            IHabitoService habitoService,
            ILogger<RegistrosController> logger)
        {
            _registroService = registroService;
            _habitoService = habitoService;
            _logger = logger;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        // GET: Registros?habitoId=5
        public async Task<IActionResult> Index(int habitoId)
        {
            var userId = GetUserId();
            var habito = await _habitoService.GetHabitoByIdAsync(habitoId, userId);

            if (habito == null)
            {
                return NotFound();
            }

            ViewBag.Habito = habito;
            var registros = await _registroService.GetRegistrosByHabitoAsync(habitoId, userId);
            return View(registros);
        }

        // GET: Registros/Create?habitoId=5
        public async Task<IActionResult> Create(int habitoId)
        {
            var userId = GetUserId();
            var habito = await _habitoService.GetHabitoByIdAsync(habitoId, userId);

            if (habito == null)
            {
                return NotFound();
            }

            ViewBag.Habito = habito;
            var dto = new CrearRegistroDTO
            {
                HabitoId = habitoId,
                Fecha = DateTime.Today
            };

            return View(dto);
        }

        // POST: Registros/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CrearRegistroDTO dto)
        {
            if (!ModelState.IsValid)
            {
                var userId = GetUserId();
                var habito = await _habitoService.GetHabitoByIdAsync(dto.HabitoId, userId);
                ViewBag.Habito = habito;
                return View(dto);
            }

            try
            {
                var userId = GetUserId();
                await _registroService.CreateRegistroAsync(dto, userId);
                TempData["SuccessMessage"] = "Registro creado exitosamente.";
                return RedirectToAction(nameof(Index), new { habitoId = dto.HabitoId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                var userId = GetUserId();
                var habito = await _habitoService.GetHabitoByIdAsync(dto.HabitoId, userId);
                ViewBag.Habito = habito;
                return View(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear registro");
                ModelState.AddModelError(string.Empty, "Error al crear el registro.");
                var userId = GetUserId();
                var habito = await _habitoService.GetHabitoByIdAsync(dto.HabitoId, userId);
                ViewBag.Habito = habito;
                return View(dto);
            }
        }

        // GET: Registros/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var userId = GetUserId();
            var registro = await _registroService.GetRegistroByIdAsync(id, userId);

            if (registro == null)
            {
                return NotFound();
            }

            var habito = await _habitoService.GetHabitoByIdAsync(registro.HabitoId, userId);
            ViewBag.Habito = habito;

            var dto = new CrearRegistroDTO
            {
                HabitoId = registro.HabitoId,
                Fecha = registro.Fecha,
                Completado = registro.Completado,
                Notas = registro.Notas
            };

            ViewBag.RegistroId = id;
            return View(dto);
        }

        // POST: Registros/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CrearRegistroDTO dto)
        {
            if (!ModelState.IsValid)
            {
                var userId = GetUserId();
                var habito = await _habitoService.GetHabitoByIdAsync(dto.HabitoId, userId);
                ViewBag.Habito = habito;
                ViewBag.RegistroId = id;
                return View(dto);
            }

            try
            {
                var userId = GetUserId();
                var result = await _registroService.UpdateRegistroAsync(id, dto, userId);

                if (!result)
                {
                    return NotFound();
                }

                TempData["SuccessMessage"] = "Registro actualizado exitosamente.";
                return RedirectToAction(nameof(Index), new { habitoId = dto.HabitoId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar registro");
                ModelState.AddModelError(string.Empty, "Error al actualizar el registro.");
                var userId = GetUserId();
                var habito = await _habitoService.GetHabitoByIdAsync(dto.HabitoId, userId);
                ViewBag.Habito = habito;
                ViewBag.RegistroId = id;
                return View(dto);
            }
        }

        // GET: Registros/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserId();
            var registro = await _registroService.GetRegistroByIdAsync(id, userId);

            if (registro == null)
            {
                return NotFound();
            }

            return View(registro);
        }

        // POST: Registros/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var userId = GetUserId();
                var registro = await _registroService.GetRegistroByIdAsync(id, userId);
                
                if (registro == null)
                {
                    return NotFound();
                }

                var habitoId = registro.HabitoId;
                var result = await _registroService.DeleteRegistroAsync(id, userId);

                if (!result)
                {
                    return NotFound();
                }

                TempData["SuccessMessage"] = "Registro eliminado exitosamente.";
                return RedirectToAction(nameof(Index), new { habitoId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar registro");
                TempData["ErrorMessage"] = "Error al eliminar el registro.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Registros/ToggleCompletado/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleCompletado(int id)
        {
            try
            {
                var userId = GetUserId();
                await _registroService.ToggleCompletadoAsync(id, userId);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cambiar estado");
                TempData["ErrorMessage"] = "Error al cambiar el estado.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
