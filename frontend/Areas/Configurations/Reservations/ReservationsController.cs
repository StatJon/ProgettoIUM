using Microsoft.AspNetCore.Mvc;

namespace frontend.Areas.Configurations.Reservations
{
    public partial class ReservationsController : Controller
    {
        public partial IActionResult Index()
        {
            return View();
        }
    }
}
