using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PAW.Models.DTO;
using PAW.Web.Models;
using PAW.Web.Services;

namespace PAW.Web.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly ISupplierService _supplierService;
        private readonly IInventoryService _inventoryService;
        private readonly ILogger<ProductController> _logger;

        public ProductController(
            IProductService productService,
            ICategoryService categoryService,
            ISupplierService supplierService,
            IInventoryService inventoryService,
            ILogger<ProductController> logger)
        {
            _productService = productService;
            _categoryService = categoryService;
            _supplierService = supplierService;
            _inventoryService = inventoryService;
            _logger = logger;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var result = await _productService.GetProductsAsync();
            return View(PagedList<ProductDTO>.Create(result, page));
        }

        // Details no carga una pantalla nueva: devuelve una Partial View que el modal inserta por AJAX
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var detail = await _productService.GetProductDetailAsync(id);
                return PartialView("_ProductDetails", detail);
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "No se pudo cargar el detalle del producto {Id}", id);
                return NotFound();
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadLookupsAsync();
            return View(new ProductDTO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductDTO dto)
        {
            if (!ModelState.IsValid)
            {
                await LoadLookupsAsync();
                return View(dto);
            }

            var created = await _productService.CreateProductAsync(dto);
            if (!created)
            {
                ModelState.AddModelError(string.Empty, "The product could not be created.");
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
                var product = await _productService.GetProductByIdAsync(id);
                await LoadLookupsAsync();
                return View(product);
            }
            catch (ApplicationException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductDTO dto)
        {
            if (id != dto.ProductId)
            {
                return BadRequest();
            }

            // El "id" de la ruta tambien intenta enlazarse a ProductDTO.Id (un Guid) y lo invalida.
            // Ese Guid no se usa al guardar, asi que se quita de la validacion.
            ModelState.Remove(nameof(ProductDTO.Id));

            if (!ModelState.IsValid)
            {
                await LoadLookupsAsync();
                return View(dto);
            }

            var updated = await _productService.UpdateProductAsync(id, dto);
            if (!updated)
            {
                ModelState.AddModelError(string.Empty, "The product could not be updated.");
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
                var product = await _productService.GetProductByIdAsync(id);
                return View(product);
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
            await _productService.DeleteProductAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // Llena las listas desplegables de categoria, supplier e inventario
        private async Task LoadLookupsAsync()
        {
            var categories = await _categoryService.GetCategoriesAsync();
            var suppliers = await _supplierService.GetSuppliersAsync();
            var inventories = await _inventoryService.GetInventoriesAsync();

            ViewBag.Categories = categories
                .Select(c => new SelectListItem(c.CategoryName, c.CategoryId.ToString())).ToList();
            ViewBag.Suppliers = suppliers
                .Select(s => new SelectListItem(s.SupplierName, s.SupplierId.ToString())).ToList();
            ViewBag.Inventories = inventories
                .Select(i => new SelectListItem($"Inventory #{i.InventoryId} (stock: {i.UnitsInStock})", i.InventoryId.ToString())).ToList();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
