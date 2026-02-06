using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TourWithJoy.Models;

namespace TourWithJoy.Controllers
{
    public class TourController : Controller
    {
        TourWithJoyContext db = new TourWithJoyContext();

        public ActionResult Index(string search, int? duration, int? minPrice, int? maxPrice)
        {
            var tours = db.Tours
                          .Where(t => t.IsActive)
                          .AsQueryable();

            // Search by name
            if (!string.IsNullOrEmpty(search))
            {
                tours = tours.Where(t => t.TourName.Contains(search));
            }

            // Filter by duration
            if (duration.HasValue)
            {
                tours = tours.Where(t => t.DurationDays == duration.Value);
            }

            // Filter by price
            if (minPrice.HasValue)
            {
                tours = tours.Where(t => t.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                tours = tours.Where(t => t.Price <= maxPrice.Value);
            }

            return View(tours.ToList());
        }


    }
}
