namespace NSCToday.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Alias : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "Alias", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.AspNetUsers", "Alias");
        }
    }
}
