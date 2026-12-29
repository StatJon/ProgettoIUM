using Microsoft.AspNetCore.Mvc;
using System;

namespace frontend.Areas.Booking
{
    [Area("Booking")]
    [Route("Booking/Date")]
    public partial class DateController : Controller
    {
        [HttpGet("")]
        [HttpGet("Index")]
        public virtual IActionResult Index(IndexViewModel model )
        {
            // TODO carica

            return View("~/Areas/Booking/Controller/Index.cshtml", model);
        }
    }
}
