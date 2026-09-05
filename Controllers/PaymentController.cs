using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Web.Mvc;
using Razorpay.Api;
using TourWithJoy.Models;


namespace TourWithJoy.Controllers
{
    public class PaymentController : BaseController
    {
        TourWithJoyContext db = new TourWithJoyContext();

        private string RazorpayKeyId = ConfigurationManager.AppSettings["RazorpayKeyId"];
        private string RazorpayKeySecret = ConfigurationManager.AppSettings["RazorpayKeySecret"];

        // GET: Payment/Checkout/5
        public ActionResult Checkout(int id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Index", "Account");
            }

            int userId = (int)Session["UserId"];

            var booking = db.Bookings.FirstOrDefault(b => b.BookingId == id && b.UserId == userId);

            if (booking == null)
            {
                TempData["Error"] = "Booking not found.";
                return RedirectToAction("MyBookings", "Booking");
            }

            if (booking.Status != "Pending")
            {
                TempData["Error"] = "This booking is not awaiting payment.";
                return RedirectToAction("MyBookings", "Booking");
            }

            // Razorpay wants amount in paise (smallest currency unit)
            int amountInPaise = (int)(booking.TotalAmount * 100);

            RazorpayClient client = new RazorpayClient(RazorpayKeyId, RazorpayKeySecret);

            Dictionary<string, object> options = new Dictionary<string, object>
            {
                { "amount", amountInPaise },
                { "currency", "INR" },
                { "receipt", "booking_" + booking.BookingId },
                { "payment_capture", 1 }
            };

            Order order = client.Order.Create(options);
            string orderId = order["id"].ToString();

            // Save order id against booking so we can verify later
            booking.RazorpayOrderId = orderId;
            db.SaveChanges();

            ViewBag.OrderId = orderId;
            ViewBag.AmountInPaise = amountInPaise;
            ViewBag.RazorpayKeyId = RazorpayKeyId;
            ViewBag.BookingId = booking.BookingId;
            ViewBag.ContactName = booking.ContactName;
            ViewBag.ContactEmail = booking.ContactEmail;
            ViewBag.ContactPhone = booking.ContactPhone;

            return View();
        }

        // POST: Payment/Verify
        [HttpPost]
        public ActionResult Verify(string razorpay_payment_id, string razorpay_order_id, string razorpay_signature)
        {
            var booking = db.Bookings.FirstOrDefault(b => b.RazorpayOrderId == razorpay_order_id);

            if (booking == null)
            {
                TempData["Error"] = "Booking not found for this payment.";
                return RedirectToAction("MyBookings", "Booking");
            }

            try
            {
                Dictionary<string, string> attributes = new Dictionary<string, string>
{
    { "razorpay_order_id", razorpay_order_id },
    { "razorpay_payment_id", razorpay_payment_id },
    { "razorpay_signature", razorpay_signature },
    { "key_secret", RazorpayKeySecret }
};

                Utils.verifyPaymentSignature(attributes);

                // Signature valid — payment is genuine
                booking.RazorpayPaymentId = razorpay_payment_id;
                booking.Status = "Confirmed";
                db.SaveChanges();

                return RedirectToAction("Confirmation", new { id = booking.BookingId });
            }
            catch (Exception)
            {
                booking.Status = "Failed";
                db.SaveChanges();

                TempData["Error"] = "Payment verification failed. Please try again.";
                return RedirectToAction("MyBookings", "Booking");
            }
        }

        // GET: Payment/Confirmation/5
        public ActionResult Confirmation(int id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Index", "Account");
            }

            int userId = (int)Session["UserId"];
            var booking = db.Bookings.FirstOrDefault(b => b.BookingId == id && b.UserId == userId);

            if (booking == null)
            {
                return RedirectToAction("MyBookings", "Booking");
            }

            return View(booking);
        }
    }
}