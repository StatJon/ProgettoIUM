using Microsoft.AspNetCore.Mvc;
using System;

namespace frontend.Areas.Booking
{
    public partial class DateController : Controller
    {
        [HttpGet]
        public virtual IActionResult Index(IndexViewModel model )
        {
            // TODO carica

            return View(model);
        }
    }
}
