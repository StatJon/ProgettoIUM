using Microsoft.AspNetCore.Mvc;

namespace frontend.Areas.Configurations.Reservations
{
    public class ReservationsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
