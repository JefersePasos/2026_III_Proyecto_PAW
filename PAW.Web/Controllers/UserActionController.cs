using Microsoft.AspNetCore.Mvc;
using PAW.Web.Services;

namespace PAW.Web.Controllers
{
    public class UserActionController : Controller
    {
        private readonly IUserActionService _service;
        private readonly ILogger<UserActionController> _logger;

        public UserActionController(IUserActionService service, ILogger<UserActionController> logger)
        {
            _service = service;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _service.GetUserActionsAsync();
            return View(result);
        }
    }
}
