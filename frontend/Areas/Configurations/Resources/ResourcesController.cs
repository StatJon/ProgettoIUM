using Microsoft.AspNetCore.Mvc;

namespace frontend.Areas.Configurations.Resources
{
    public class ResourcesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
