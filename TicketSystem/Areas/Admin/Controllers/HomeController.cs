using Microsoft.AspNetCore.Mvc;

namespace TicketSystem.Areas.Admin.Controllers
{

    [Area("Admin")]
    public class HomeController : Controller
    {

        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }


        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }












        //END
    }
}
