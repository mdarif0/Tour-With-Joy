using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace TourWithJoy.Models.ViewModels
{
    public class BookingCreateViewModel
    {
        public int TourId { get; set; }
        public string TourName { get; set; }
        public string ImagePath { get; set; }
        public decimal PricePerPerson { get; set; }
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Please enter your full name")]
        public string ContactName { get; set; }

        [Required(ErrorMessage = "Please enter your phone number")]
        [Phone(ErrorMessage = "Enter a valid phone number")]
        public string ContactPhone { get; set; }

        [Required(ErrorMessage = "Please enter your email")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        public string ContactEmail { get; set; }

        [Required(ErrorMessage = "Please select a travel date")]
        [DataType(DataType.Date)]
        public DateTime TravelDate { get; set; }

        [Required]
        [Range(1, 20, ErrorMessage = "Number of people must be between 1 and 20")]
        public int NumberOfPeople { get; set; } = 1;
    }
}