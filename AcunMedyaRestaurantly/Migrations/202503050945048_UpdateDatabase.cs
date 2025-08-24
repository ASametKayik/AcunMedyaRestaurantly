namespace AcunMedyaRestaurantly.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateDatabase : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Producds", "Description", c => c.String());
            DropColumn("dbo.Producds", "Descriptiion");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Producds", "Descriptiion", c => c.String());
            DropColumn("dbo.Producds", "Description");
        }
    }
}
