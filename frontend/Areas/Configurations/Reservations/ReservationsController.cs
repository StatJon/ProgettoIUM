using Microsoft.AspNetCore.Mvc;

namespace frontend.Areas.Configurations.Reservations
{
    [Area("Configurations")]
    public partial class ReservationsController : Controller
    {
        public virtual IActionResult Index()
        {
            return View();
        }
    }
}
