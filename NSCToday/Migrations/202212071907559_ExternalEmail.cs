namespace NSCToday.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ExternalEmail : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ExternalEmails",
                c => new
                    {
                        ExternalEmailID = c.Int(nullable: false, identity: true),
                        EmailAddress = c.String(nullable: false),
                        FirstName = c.String(),
                        LastName = c.String(),
                    })
                .PrimaryKey(t => t.ExternalEmailID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.ExternalEmails");
        }
    }
}
