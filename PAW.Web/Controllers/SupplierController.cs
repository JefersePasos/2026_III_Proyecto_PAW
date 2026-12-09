using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PAW.Models.DTO;
using PAW.Web.Models;
using PAW.Web.Services;

namespace PAW.Web.Controllers
{
    public class SupplierController : Controller
    {
        private readonly ISupplierService _service;
        private readonly IProductService _productService;
        private readonly ILogger<SupplierController> _logger;

        public SupplierController(ISupplierService service, IProductService productService, ILogger<SupplierController> logger)
        {
            _service = service;
            _productService = productService;
            _logger = logger;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var result = await _service.GetSuppliersAsync();
            return View(PagedList<SupplierDTO>.Create(result, page));
        }

        // Details no carga una pantalla nueva: devuelve una Partial View que el modal inserta por AJAX
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var item = await _service.GetSupplierByIdAsync(id);
                var products = (await _productService.GetProductsAsync())
                    .Where(p => p.SupplierId == id).ToList();
                return PartialView("_SupplierDetails", new EntityWithProducts<SupplierDTO> { Entity = item, Products = products });
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "No se pudo cargar el detalle de Supplier {Id}", id);
                return NotFound();
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View(new SupplierDTO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SupplierDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var created = await _service.CreateSupplierAsync(dto);
            if (!created)
            {
                ModelState.AddModelError(string.Empty, "The record could not be created.");
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var item = await _service.GetSupplierByIdAsync(id);
                return View(item);
            }
            catch (ApplicationException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SupplierDTO dto)
        {
            // El id de la ruta es la llave del registro
            dto.SupplierId = id;
            ModelState.Remove(nameof(SupplierDTO.SupplierId));

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var updated = await _service.UpdateSupplierAsync(id, dto);
            if (!updated)
            {
                ModelState.AddModelError(string.Empty, "The record could not be updated.");
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var item = await _service.GetSupplierByIdAsync(id);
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
                await _service.DeleteSupplierAsync(id);
            }
            catch (ApplicationException ex)
            {
                // Normalmente: el registro esta en uso por otros (llave foranea)
                _logger.LogWarning(ex, "No se pudo eliminar Supplier {Id}", id);
                TempData["Error"] = "The record could not be deleted. It may be in use by other records.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
