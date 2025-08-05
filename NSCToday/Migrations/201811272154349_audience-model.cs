namespace NSCToday.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class audiencemodel : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Audience",
                c => new
                    {
                        AudienceID = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Email = c.String(nullable: false),
                        Active = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.AudienceID);
            
            //DropColumn("dbo.Announcements", "Audience");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Announcements", "Audience", c => c.String(nullable: false));
            DropTable("dbo.Audience");
        }
    }
}
