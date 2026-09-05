using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TourWithJoy.Models;

public class AdminBookingsController : AdminBaseController
{
    private TourWithJoyContext db = new TourWithJoyContext();

    public ActionResult Index()
    {
        var bookings = db.Bookings
                         .Include("User")
                         .Include("Tour")
                         .ToList();

        return View(bookings);
    }

    public ActionResult Confirm(int id)
    {
        var booking = db.Bookings.Find(id);
        booking.Status = "Confirmed";
        db.SaveChanges();
        return RedirectToAction("Index");
    }

    public ActionResult Cancel(int id)
    {
        var booking = db.Bookings.Find(id);
        booking.Status = "Cancelled";
        db.SaveChanges();
        return RedirectToAction("Index");
    }

    //this code is added basically for details of booking in admin panel

    public ActionResult Details(int id)
    {
        var booking = db.Bookings
                         .Include("User")
                         .Include("Tour")
                         .FirstOrDefault(b => b.BookingId == id);

        if (booking == null)
        {
            return HttpNotFound();
        }

        return View(booking);
    }
}