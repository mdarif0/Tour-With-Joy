using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TourWithJoy.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        public int UserId { get; set; }
        public int TourId { get; set; }

        public DateTime BookingDate { get; set; }

        public DateTime TravelDate { get; set; }
        public int NumberOfPeople { get; set; }
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string ContactEmail { get; set; }
        public decimal TotalAmount { get; set; }

        // NEW — Payment tracking
        public string RazorpayOrderId { get; set; }
        public string RazorpayPaymentId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        [ForeignKey("TourId")]
        public Tour Tour { get; set; }

        public string Status { get; set; } // Pending, Confirmed, Cancelled
    }
}