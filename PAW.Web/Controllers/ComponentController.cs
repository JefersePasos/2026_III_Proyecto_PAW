using Microsoft.AspNetCore.Mvc;
using PAW.Web.Services;

namespace PAW.Web.Controllers
{
    public class ComponentController : Controller
    {
        private readonly IComponentService _service;
        private readonly ILogger<ComponentController> _logger;

        public ComponentController(IComponentService service, ILogger<ComponentController> logger)
        {
            _service = service;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _service.GetComponentsAsync();
            return View(result);
        }
    }
}
