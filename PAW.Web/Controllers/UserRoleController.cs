using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PAW.Models.DTO;
using PAW.Web.Models;
using PAW.Web.Services;

namespace PAW.Web.Controllers
{
    public class UserRoleController : Controller
    {
        private readonly IUserRoleService _service;
        private readonly IRoleService _roleService;
        private readonly IUserService _userService;
        private readonly ILogger<UserRoleController> _logger;

        public UserRoleController(IUserRoleService service, IRoleService roleService, IUserService userService, ILogger<UserRoleController> logger)
        {
            _service = service;
            _roleService = roleService;
            _userService = userService;
            _logger = logger;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var result = await _service.GetUserRolesAsync();
            return View(PagedList<UserRoleDTO>.Create(result, page));
        }

        // Details no carga una pantalla nueva: devuelve una Partial View que el modal inserta por AJAX
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var item = await _service.GetUserRoleByIdAsync(id);
                return PartialView("_UserRoleDetails", item);
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "No se pudo cargar el detalle de UserRole {Id}", id);
                return NotFound();
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadLookupsAsync();
            return View(new UserRoleDTO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserRoleDTO dto)
        {
            if (!ModelState.IsValid)
            {
                await LoadLookupsAsync();
                return View(dto);
            }

            var created = await _service.CreateUserRoleAsync(dto);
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
                var item = await _service.GetUserRoleByIdAsync(id);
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
        public async Task<IActionResult> Edit(int id, UserRoleDTO dto)
        {
            // El id de la ruta es la llave del registro
            dto.Id = id;
            ModelState.Remove(nameof(UserRoleDTO.Id));

            if (!ModelState.IsValid)
            {
                await LoadLookupsAsync();
                return View(dto);
            }

            var updated = await _service.UpdateUserRoleAsync(id, dto);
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
                var item = await _service.GetUserRoleByIdAsync(id);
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
                await _service.DeleteUserRoleAsync(id);
            }
            catch (ApplicationException ex)
            {
                // Normalmente: el registro esta en uso por otros (llave foranea)
                _logger.LogWarning(ex, "No se pudo eliminar UserRole {Id}", id);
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
            var users = await _userService.GetUsersAsync();
            ViewBag.Users = users
                .Select(x => new SelectListItem(x.Username, x.UserId.ToString())).ToList();
        }
    }
}
