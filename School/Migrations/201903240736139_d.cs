namespace School.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class d : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.DataSchoolWorkeds", "internet", c => c.Boolean(nullable: false));
            AlterColumn("dbo.DataSchoolWorkeds", "Room", c => c.Boolean(nullable: false));

        }
        
        public override void Down()
        {
            AlterColumn("dbo.DataSchoolWorkeds", "Room", c => c.Boolean());
            AlterColumn("dbo.DataSchoolWorkeds", "internet", c => c.Boolean());
        }
    }
}
