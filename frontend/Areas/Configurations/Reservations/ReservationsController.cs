using Microsoft.AspNetCore.Mvc;

namespace frontend.Areas.Configurations.Reservations
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
