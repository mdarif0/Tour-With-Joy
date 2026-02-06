using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace TourWithJoy.Models
{
    public class Tour
    {
        public int TourId { get; set; }

        [Required]
        public string TourName { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public int DurationDays { get; set; }

        public string ImagePath { get; set; }

        public bool IsActive { get; set; }


    }
}
