using Microsoft.AspNetCore.Mvc;

namespace frontend.Areas.Configurations.Resources
{
    public partial class ResourcesController : Controller
    {
        public partial IActionResult Index()
        {
            return View();
        }
    }
}
