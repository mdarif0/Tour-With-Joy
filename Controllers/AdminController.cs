using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TourWithJoy.Models;


public class AdminController : AdminBaseController
{
    private TourWithJoyContext db = new TourWithJoyContext();

    public ActionResult Dashboard()
    {
        ViewBag.TotalTours = db.Tours.Count();
        ViewBag.TotalBookings = db.Bookings.Count();
        ViewBag.TotalUsers = db.Users.Count();

        return View();
    }
}
