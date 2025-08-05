namespace NSCToday.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedApproverAnnouncements : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Announcements", "Approver", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Announcements", "Approver");
        }
    }
}
