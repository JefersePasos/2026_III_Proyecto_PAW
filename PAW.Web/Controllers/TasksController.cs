using Microsoft.AspNetCore.Mvc;
using PAW.Models.DTO;
using PAW.Web.Models;
using PAW.Web.Services;

namespace PAW.Web.Controllers
{
    // Pantalla de Tasks que trabaja contra PAW.MinimalAPI
    public class TasksController : Controller
    {
        private readonly ITasksService _service;
        private readonly ILogger<TasksController> _logger;

        public TasksController(ITasksService service, ILogger<TasksController> logger)
        {
            _service = service;
            _logger = logger;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var result = await _service.GetTasksAsync();
            return View(PagedList<PawTaskDTO>.Create(result, page));
        }

        // Details no carga una pantalla nueva: devuelve una Partial View que el modal inserta por AJAX
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var item = await _service.GetTaskByIdAsync(id);
                return PartialView("_TasksDetails", item);
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "No se pudo cargar el detalle de la tarea {Id}", id);
                return NotFound();
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new PawTaskDTO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PawTaskDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                await _service.CreateTaskAsync(dto);
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "No se pudo crear la tarea");
                ModelState.AddModelError(string.Empty, "The task could not be created.");
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var item = await _service.GetTaskByIdAsync(id);
                return View(item);
            }
            catch (ApplicationException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PawTaskDTO dto)
        {
            // El id de la ruta es la llave del registro
            dto.Id = id;
            ModelState.Remove(nameof(PawTaskDTO.Id));

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                await _service.UpdateTaskAsync(id, dto);
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "No se pudo actualizar la tarea {Id}", id);
                ModelState.AddModelError(string.Empty, "The task could not be updated.");
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var item = await _service.GetTaskByIdAsync(id);
                return View(item);
            }
            catch (ApplicationException)
            {
                return NotFound();
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _service.DeleteTaskAsync(id);
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "No se pudo eliminar la tarea {Id}", id);
                TempData["Error"] = "The task could not be deleted.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
