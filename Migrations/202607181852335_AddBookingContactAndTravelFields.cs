
namespace Tour_With_Joy.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddBookingContactAndTravelFields : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Bookings", "TravelDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Bookings", "NumberOfPeople", c => c.Int(nullable: false));
            AddColumn("dbo.Bookings", "ContactName", c => c.String());
            AddColumn("dbo.Bookings", "ContactPhone", c => c.String());
            AddColumn("dbo.Bookings", "ContactEmail", c => c.String());
            AddColumn("dbo.Bookings", "TotalAmount", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Bookings", "TotalAmount");
            DropColumn("dbo.Bookings", "ContactEmail");
            DropColumn("dbo.Bookings", "ContactPhone");
            DropColumn("dbo.Bookings", "ContactName");
            DropColumn("dbo.Bookings", "NumberOfPeople");
            DropColumn("dbo.Bookings", "TravelDate");
        }
    }
}
