namespace NSCToday.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class views : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Announcements", "Views", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Announcements", "Views");
        }
    }
}
