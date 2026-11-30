namespace School.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class s : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.DataSchoolWorkeds", "internet", c => c.Boolean());
            AlterColumn("dbo.DataSchoolWorkeds", "Room", c => c.Boolean());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.DataSchoolWorkeds", "Room", c => c.Boolean(nullable: false));
            AlterColumn("dbo.DataSchoolWorkeds", "internet", c => c.Boolean(nullable: false));
        }
    }
}
