namespace Tour_With_Joy.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddIsActiveToTour : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tours", "IsActive", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tours", "IsActive");
        }
    }
}
