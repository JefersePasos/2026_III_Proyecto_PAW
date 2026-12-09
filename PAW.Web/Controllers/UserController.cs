using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PAW.Models.DTO;
using PAW.Web.Models;
using PAW.Web.Services;

namespace PAW.Web.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _service;
        private readonly IRoleService _roleService;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserService service, IRoleService roleService, ILogger<UserController> logger)
        {
            _service = service;
            _roleService = roleService;
            _logger = logger;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var result = await _service.GetUsersAsync();
            return View(PagedList<UserDTO>.Create(result, page));
        }

        // Details no carga una pantalla nueva: devuelve una Partial View que el modal inserta por AJAX
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var item = await _service.GetUserByIdAsync(id);
                return PartialView("_UserDetails", item);
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "No se pudo cargar el detalle de User {Id}", id);
                return NotFound();
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadLookupsAsync();
            return View(new UserDTO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserDTO dto)
        {
            if (!ModelState.IsValid)
            {
                await LoadLookupsAsync();
                return View(dto);
            }

            var created = await _service.CreateUserAsync(dto);
            if (!created)
            {
                ModelState.AddModelError(string.Empty, "The record could not be created.");
                await LoadLookupsAsync();
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var item = await _service.GetUserByIdAsync(id);
                await LoadLookupsAsync();
                return View(item);
            }
            catch (ApplicationException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserDTO dto)
        {
            // El id de la ruta es la llave del registro
            dto.UserId = id;
            ModelState.Remove(nameof(UserDTO.UserId));

            if (!ModelState.IsValid)
            {
                await LoadLookupsAsync();
                return View(dto);
            }

            var updated = await _service.UpdateUserAsync(id, dto);
            if (!updated)
            {
                ModelState.AddModelError(string.Empty, "The record could not be updated.");
                await LoadLookupsAsync();
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var item = await _service.GetUserByIdAsync(id);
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
                await _service.DeleteUserAsync(id);
            }
            catch (ApplicationException ex)
            {
                // Normalmente: el registro esta en uso por otros (llave foranea)
                _logger.LogWarning(ex, "No se pudo eliminar User {Id}", id);
                TempData["Error"] = "The record could not be deleted. It may be in use by other records.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Llena las listas desplegables del formulario
        private async Task LoadLookupsAsync()
        {
            var roles = await _roleService.GetRolesAsync();
            ViewBag.Roles = roles
                .Select(x => new SelectListItem(x.RoleName, x.RoleId.ToString())).ToList();
        }
    }
}
