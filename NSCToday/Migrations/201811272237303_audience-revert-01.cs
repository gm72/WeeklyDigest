namespace NSCToday.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class audiencerevert01 : DbMigration
    {
        public override void Up()
        {
            DropTable("dbo.Audience");
        }
        
        public override void Down()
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
            
        }
    }
}
