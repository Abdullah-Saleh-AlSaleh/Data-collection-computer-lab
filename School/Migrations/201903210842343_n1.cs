namespace School.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class n1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DataSchoolWorkeds", "internet", c => c.Boolean(nullable: false));
            AddColumn("dbo.DataSchoolWorkeds", "Room", c => c.Boolean(nullable: false));
            DropColumn("dbo.DataSchoolWorkeds", "Yse");
            DropColumn("dbo.DataSchoolWorkeds", "NO");
            DropColumn("dbo.DataSchoolWorkeds", "Yse2");
            DropColumn("dbo.DataSchoolWorkeds", "NO2");
        }
        
        public override void Down()
        {
            AddColumn("dbo.DataSchoolWorkeds", "NO2", c => c.Boolean(nullable: false));
            AddColumn("dbo.DataSchoolWorkeds", "Yse2", c => c.Boolean(nullable: false));
            AddColumn("dbo.DataSchoolWorkeds", "NO", c => c.Boolean(nullable: false));
            AddColumn("dbo.DataSchoolWorkeds", "Yse", c => c.Boolean(nullable: false));
            DropColumn("dbo.DataSchoolWorkeds", "Room");
            DropColumn("dbo.DataSchoolWorkeds", "internet");
        }
    }
}
