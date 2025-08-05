namespace NSCToday.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class audiencemodel01 : DbMigration
    {
        public override void Up()
        {
            //AddColumn("dbo.Announcements", "Audience", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Announcements", "Audience");
        }
    }
}
