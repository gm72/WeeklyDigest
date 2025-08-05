namespace NSCToday.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class linkurls : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Announcements", "linkUrl1", c => c.String());
            AddColumn("dbo.Announcements", "linkDescription1", c => c.String());
            AddColumn("dbo.Announcements", "linkUrl2", c => c.String());
            AddColumn("dbo.Announcements", "linkDescription2", c => c.String());
            AddColumn("dbo.Announcements", "linkUrl3", c => c.String());
            AddColumn("dbo.Announcements", "linkDescription3", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Announcements", "linkDescription3");
            DropColumn("dbo.Announcements", "linkUrl3");
            DropColumn("dbo.Announcements", "linkDescription2");
            DropColumn("dbo.Announcements", "linkUrl2");
            DropColumn("dbo.Announcements", "linkDescription1");
            DropColumn("dbo.Announcements", "linkUrl1");
        }
    }
}
