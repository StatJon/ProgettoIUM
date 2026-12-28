using Microsoft.AspNetCore.Mvc;

namespace frontend.Areas.Configurations.Employees
{
    [Area("Configurations")]
    public partial class EmployeesController : Controller
    {
        public virtual IActionResult Index()
        {
            return View();
        }
    }
}
