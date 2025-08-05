namespace NSCToday.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class studentsstaffcolumn : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Announcements", "Students", c => c.Boolean(nullable: false));
            AddColumn("dbo.Announcements", "Staff", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Announcements", "Staff");
            DropColumn("dbo.Announcements", "Students");
        }
    }
}
