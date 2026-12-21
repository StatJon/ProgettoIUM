using Microsoft.AspNetCore.Mvc;

namespace frontend.Areas.Configurations.Resources
{
    public partial class ResourcesController : Controller
    {
        public virtual IActionResult Index()
        {
            return View();
        }
    }
}
