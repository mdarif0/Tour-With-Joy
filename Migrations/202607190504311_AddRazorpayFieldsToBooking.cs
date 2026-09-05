namespace Tour_With_Joy.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddRazorpayFieldsToBooking : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Bookings", "RazorpayOrderId", c => c.String());
            AddColumn("dbo.Bookings", "RazorpayPaymentId", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Bookings", "RazorpayPaymentId");
            DropColumn("dbo.Bookings", "RazorpayOrderId");
        }
    }
}
