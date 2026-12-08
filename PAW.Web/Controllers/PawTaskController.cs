using Microsoft.AspNetCore.Mvc;
using PAW.Web.Services;

namespace PAW.Web.Controllers
{
    public class PawTaskController : Controller
    {
        private readonly IPawTaskService _service;
        private readonly ILogger<PawTaskController> _logger;

        public PawTaskController(IPawTaskService service, ILogger<PawTaskController> logger)
        {
            _service = service;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _service.GetPawTasksAsync();
            return View(result);
        }
    }
}
