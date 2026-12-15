using Microsoft.AspNetCore.Mvc;

namespace frontend.Areas.Reservations.Controller
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
