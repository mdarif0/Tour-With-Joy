using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TourWithJoy.Models;
using TourWithJoy.Models.ViewModels;

namespace TourWithJoy.Controllers
{
    public class BookingController : BaseController
    {
        TourWithJoyContext db = new TourWithJoyContext();

        // GET: Booking/Create
        // GET: Booking/Create
        public ActionResult Create(int tourId)
        {
            // 🔴 CHANGE 1: Check login
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Step 1: Get logged-in user
            int userId = (int)Session["UserId"];

            // Step 2: Check if booking already exists (not cancelled)
            // 🔴 CHANGE 2: Block ONLY if status is Pending
            bool alreadyBooked = db.Bookings.Any(b =>
                b.TourId == tourId &&
                b.UserId == userId &&
                b.Status == "Pending"
            
            );

            if (alreadyBooked )
            {  
                TempData["Error"] = "You have already booked this tour.";
                return RedirectToAction("Index", "Tour");
            }

            // Step 3: Create booking
            var booking = new Booking
            {
                TourId = tourId,
                UserId = userId,
                BookingDate = DateTime.Now,
                Status = "Pending"
            };

            db.Bookings.Add(booking);
            db.SaveChanges();

            TempData["Success"] = "Tour booked successfully!";
            return RedirectToAction("Index", "Tour");
        }

        // mybooking section
        public ActionResult MyBookings()
        {
            // 🔴 CHANGE 3: Check login
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = (int)Session["UserId"];

            var bookings = db.Bookings
                .Where(b => b.UserId == userId)
                .Select(b => new BookingViewModel
                {
                    TourName = b.Tour.TourName,
                    DurationDays = b.Tour.DurationDays,
                    Price = b.Tour.Price,
                    BookingDate = b.BookingDate,
                    Status = b.Status,
                    BookingId = b.BookingId


                })
                .ToList();

            return View(bookings);
        }
        //this is for cancel the booking 
        // 🔴 CHANGE 1: Cancel booking
        public ActionResult Cancel(int id)
        {
            // Login check
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = (int)Session["UserId"];

            var booking = db.Bookings.FirstOrDefault(b => b.BookingId == id && b.UserId == userId);

            if (booking == null)
            {
                return HttpNotFound();
            }

            // Only allow cancel if booking is still Pending
            if (booking.Status == "Pending")
            {
                booking.Status = "Cancelled";
                db.SaveChanges();

                TempData["Success"] = "Booking cancelled successfully.";
            }
            else
            {
                TempData["Error"] = "This booking cannot be cancelled.";
            }

            return RedirectToAction("MyBookings");
        }


    }
}
