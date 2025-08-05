namespace NSCToday.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenameAccountToSettings : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Accounts", newName: "Settings");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.Settings", newName: "Accounts");
        }
    }
}
