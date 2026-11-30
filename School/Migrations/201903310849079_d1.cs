namespace School.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class d1 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.DataSchcools", "SchoolEmail", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.DataSchcools", "SchoolEmail", c => c.String(nullable: false));
        }
    }
}
