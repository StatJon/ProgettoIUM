using Microsoft.AspNetCore.Mvc;

namespace frontend.Areas.Configurations.Employees
{
    public class EmployeesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
