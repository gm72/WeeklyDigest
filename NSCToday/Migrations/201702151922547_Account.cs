namespace NSCToday.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Account : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "FirstName", c => c.String());
            AddColumn("dbo.AspNetUsers", "LastName", c => c.String());
            AddColumn("dbo.AspNetUsers", "Subscription", c => c.Boolean(nullable: false));
            AddColumn("dbo.AspNetUsers", "Frequency", c => c.Int(nullable: false));
            AddColumn("dbo.AspNetUsers", "WeekDays", c => c.Int(nullable: false));
            AddColumn("dbo.AspNetUsers", "AccessLevel", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AspNetUsers", "AccessLevel");
            DropColumn("dbo.AspNetUsers", "WeekDays");
            DropColumn("dbo.AspNetUsers", "Frequency");
            DropColumn("dbo.AspNetUsers", "Subscription");
            DropColumn("dbo.AspNetUsers", "LastName");
            DropColumn("dbo.AspNetUsers", "FirstName");
        }
    }
}
