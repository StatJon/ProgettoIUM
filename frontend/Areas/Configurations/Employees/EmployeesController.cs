using Microsoft.AspNetCore.Mvc;

namespace frontend.Areas.Configurations.Employees
{
    public partial class EmployeesController : Controller
    {
        public virtual IActionResult Index()
        {
            return View();
        }
    }
}
