using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TourWithJoy.Models.ViewModels
{
    public class BookingViewModel
    {
       

        public string TourName { get; set; }
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public System.DateTime BookingDate { get; set; }

        public string Status { get; set; }

        public int BookingId { get; set; }

    }
}
