using Microsoft.AspNetCore.Mvc;
using System;

namespace frontend.Areas.Reservations
{
    public partial class DateController : Controller
    {
        [HttpGet]
        public partial IActionResult Index(IndexViewModel model )
        {
            // TODO carica

            return View(model);
        }
    }
}
