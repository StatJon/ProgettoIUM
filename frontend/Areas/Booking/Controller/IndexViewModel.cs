using Microsoft.AspNetCore.Mvc;
using System;

namespace frontend.Areas.Booking
{
    public class IndexViewModel
    {
        public DateOnly? Date { get; set; }

        [Flags]
        public enum ResourceType { desk = 1, vehicle = 2, room = 4}

        public ResourceType? Resources { get; set; }
    }
}
