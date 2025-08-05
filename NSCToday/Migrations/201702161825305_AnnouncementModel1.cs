namespace NSCToday.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AnnouncementModel1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Announcements", "UserId", c => c.String(maxLength: 128));
            CreateIndex("dbo.Announcements", "UserId");
            AddForeignKey("dbo.Announcements", "UserId", "dbo.AspNetUsers", "Id");
            DropColumn("dbo.Announcements", "Name");
            DropColumn("dbo.Announcements", "Email");
            DropColumn("dbo.Announcements", "PhoneNumber");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Announcements", "PhoneNumber", c => c.String());
            AddColumn("dbo.Announcements", "Email", c => c.String());
            AddColumn("dbo.Announcements", "Name", c => c.String());
            DropForeignKey("dbo.Announcements", "UserId", "dbo.AspNetUsers");
            DropIndex("dbo.Announcements", new[] { "UserId" });
            DropColumn("dbo.Announcements", "UserId");
        }
    }
}
