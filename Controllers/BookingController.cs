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
        // GET: Booking/Create
        public ActionResult Create(int tourId)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Index", "Account"); // FIXED: was "Login"
            }

            var tour = db.Tours.FirstOrDefault(t => t.TourId == tourId && t.IsActive);

            if (tour == null)
            {
                TempData["Error"] = "Tour not found.";
                return RedirectToAction("Index", "Tour");
            }

            var model = new BookingCreateViewModel
            {
                TourId = tour.TourId,
                TourName = tour.TourName,
                ImagePath = tour.ImagePath,
                PricePerPerson = tour.Price,
                DurationDays = tour.DurationDays,
                NumberOfPeople = 1,
                TravelDate = DateTime.Now.AddDays(7)
            };

            return View(model);
        }

        // POST: Booking/Create
        [HttpPost]
        public ActionResult Create(BookingCreateViewModel model)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Index", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            int userId = (int)Session["UserId"];

            bool alreadyBooked = db.Bookings.Any(b =>
                b.TourId == model.TourId &&
                b.UserId == userId &&
                b.Status == "Pending"
            );

            if (alreadyBooked)
            {
                TempData["Error"] = "You already have a pending booking for this tour.";
                return RedirectToAction("Index", "Tour");
            }

            var tour = db.Tours.FirstOrDefault(t => t.TourId == model.TourId);
            if (tour == null)
            {
                TempData["Error"] = "Tour not found.";
                return RedirectToAction("Index", "Tour");
            }

            var booking = new Booking
            {
                TourId = model.TourId,
                UserId = userId,
                BookingDate = DateTime.Now,
                TravelDate = model.TravelDate,
                NumberOfPeople = model.NumberOfPeople,
                ContactName = model.ContactName,
                ContactPhone = model.ContactPhone,
                ContactEmail = model.ContactEmail,
                TotalAmount = tour.Price * model.NumberOfPeople,
                Status = "Pending"
            };

            db.Bookings.Add(booking);
            db.SaveChanges();

            // TEMPORARY: next step we'll change this to redirect to Payment/Checkout
            return RedirectToAction("Checkout", "Payment", new { id = booking.BookingId });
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
