namespace NSCToday.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class removeaudience : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Announcements", "Audience");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Announcements", "Audience", c => c.String(nullable: false));
        }
    }
}
