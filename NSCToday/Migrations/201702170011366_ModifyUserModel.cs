namespace NSCToday.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ModifyUserModel : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "FirstName", c => c.String());
            AddColumn("dbo.AspNetUsers", "LastName", c => c.String());
            AddColumn("dbo.AspNetUsers", "Subscription", c => c.Boolean(nullable: false));
            AddColumn("dbo.AspNetUsers", "Frequency", c => c.Int(nullable: false));
            AddColumn("dbo.AspNetUsers", "WeekDays", c => c.Int(nullable: false));
            AddColumn("dbo.AspNetUsers", "AccessLevel", c => c.Int(nullable: false));
            DropTable("dbo.Settings");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Settings",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        UserId = c.String(),
                        Username = c.String(),
                        FirstName = c.String(nullable: false),
                        LastName = c.String(nullable: false),
                        Email = c.String(nullable: false),
                        Subscription = c.Boolean(nullable: false),
                        Frequency = c.Int(nullable: false),
                        WeekDays = c.Int(nullable: false),
                        AccessLevel = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            DropColumn("dbo.AspNetUsers", "AccessLevel");
            DropColumn("dbo.AspNetUsers", "WeekDays");
            DropColumn("dbo.AspNetUsers", "Frequency");
            DropColumn("dbo.AspNetUsers", "Subscription");
            DropColumn("dbo.AspNetUsers", "LastName");
            DropColumn("dbo.AspNetUsers", "FirstName");
        }
    }
}
