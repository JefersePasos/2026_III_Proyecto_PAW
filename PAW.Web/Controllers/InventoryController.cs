using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PAW.Models.DTO;
using PAW.Web.Models;
using PAW.Web.Services;

namespace PAW.Web.Controllers
{
    public class InventoryController : Controller
    {
        private readonly IInventoryService _service;
        private readonly IProductService _productService;
        private readonly ILogger<InventoryController> _logger;

        public InventoryController(IInventoryService service, IProductService productService, ILogger<InventoryController> logger)
        {
            _service = service;
            _productService = productService;
            _logger = logger;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var result = await _service.GetInventoriesAsync();
            return View(PagedList<InventoryDTO>.Create(result, page));
        }

        // Details no carga una pantalla nueva: devuelve una Partial View que el modal inserta por AJAX
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var item = await _service.GetInventoryByIdAsync(id);
                var products = (await _productService.GetProductsAsync())
                    .Where(p => p.InventoryId == id).ToList();
                return PartialView("_InventoryDetails", new EntityWithProducts<InventoryDTO> { Entity = item, Products = products });
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "No se pudo cargar el detalle de Inventory {Id}", id);
                return NotFound();
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadLookupsAsync();
            return View(new InventoryDTO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(InventoryDTO dto)
        {
            if (!ModelState.IsValid)
            {
                await LoadLookupsAsync();
                return View(dto);
            }

            var created = await _service.CreateInventoryAsync(dto);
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
                var item = await _service.GetInventoryByIdAsync(id);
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
        public async Task<IActionResult> Edit(int id, InventoryDTO dto)
        {
            // El id de la ruta es la llave del registro
            dto.InventoryId = id;
            ModelState.Remove(nameof(InventoryDTO.InventoryId));

            if (!ModelState.IsValid)
            {
                await LoadLookupsAsync();
                return View(dto);
            }

            var updated = await _service.UpdateInventoryAsync(id, dto);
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
                var item = await _service.GetInventoryByIdAsync(id);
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
                await _service.DeleteInventoryAsync(id);
            }
            catch (ApplicationException ex)
            {
                // Normalmente: el registro esta en uso por otros (llave foranea)
                _logger.LogWarning(ex, "No se pudo eliminar Inventory {Id}", id);
                TempData["Error"] = "The record could not be deleted. It may be in use by other records.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Llena las listas desplegables del formulario
        private async Task LoadLookupsAsync()
        {
            var products = await _productService.GetProductsAsync();
            ViewBag.Products = products
                .Select(x => new SelectListItem(x.Name, x.ProductId.ToString())).ToList();
        }
    }
}
