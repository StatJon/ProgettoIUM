using Microsoft.AspNetCore.Mvc;

namespace frontend.Areas.Configurations.Resources
{
    [Area("Configurations")]
    public partial class ResourcesController : AuthenticatedBaseController
    {
        [HttpGet]
        public virtual IActionResult Index()
        {
            return View();
        }
    }
}