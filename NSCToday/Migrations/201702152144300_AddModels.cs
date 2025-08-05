namespace NSCToday.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddModels : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Accounts",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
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
            
            CreateTable(
                "dbo.Announcements",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        CategoryID = c.Int(nullable: false),
                        Name = c.String(),
                        Email = c.String(),
                        PhoneNumber = c.String(),
                        EventName = c.String(nullable: false),
                        DayPosted = c.DateTime(nullable: false),
                        AnnouncementContent = c.String(nullable: false),
                        MoreInfo = c.String(),
                        Approved = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Categories", t => t.CategoryID, cascadeDelete: true)
                .Index(t => t.CategoryID);
            
            CreateTable(
                "dbo.Categories",
                c => new
                    {
                        CategoryID = c.Int(nullable: false, identity: true),
                        Item = c.String(nullable: false),
                        Approver = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.CategoryID);
            
            DropColumn("dbo.AspNetUsers", "FirstName");
            DropColumn("dbo.AspNetUsers", "LastName");
            DropColumn("dbo.AspNetUsers", "Subscription");
            DropColumn("dbo.AspNetUsers", "Frequency");
            DropColumn("dbo.AspNetUsers", "WeekDays");
            DropColumn("dbo.AspNetUsers", "AccessLevel");
        }
        
        public override void Down()
        {
            AddColumn("dbo.AspNetUsers", "AccessLevel", c => c.Int(nullable: false));
            AddColumn("dbo.AspNetUsers", "WeekDays", c => c.Int(nullable: false));
            AddColumn("dbo.AspNetUsers", "Frequency", c => c.Int(nullable: false));
            AddColumn("dbo.AspNetUsers", "Subscription", c => c.Boolean(nullable: false));
            AddColumn("dbo.AspNetUsers", "LastName", c => c.String());
            AddColumn("dbo.AspNetUsers", "FirstName", c => c.String());
            DropForeignKey("dbo.Announcements", "CategoryID", "dbo.Categories");
            DropIndex("dbo.Announcements", new[] { "CategoryID" });
            DropTable("dbo.Categories");
            DropTable("dbo.Announcements");
            DropTable("dbo.Accounts");
        }
    }
}
