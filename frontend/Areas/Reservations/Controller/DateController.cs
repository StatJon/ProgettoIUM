using Microsoft.AspNetCore.Mvc;
using System;

namespace frontend.Areas.Reservations
{
    public class DateController : Controller
    {
        [HttpGet]
        public IActionResult Index(IndexViewModel model )
        {
            // TODO carica

            return View(model);
        }
    }
}
