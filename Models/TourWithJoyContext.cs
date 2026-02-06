using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace TourWithJoy.Models
{
    public class TourWithJoyContext : DbContext
    {
        // Constructor: tells EF which DB to use
        public TourWithJoyContext() : base("TourWithJoyDB")
        {
        }

        // Tables
        public DbSet<User> Users { get; set; }
        public DbSet<Tour> Tours { get; set; }
        public DbSet<Booking> Bookings { get; set; }
    }
}
