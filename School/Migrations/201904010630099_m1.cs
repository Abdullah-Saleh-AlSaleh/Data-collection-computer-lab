namespace School.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class m1 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.DataSchoolWorkeds", "ReceivedDate", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.DataSchoolWorkeds", "ReceivedDate", c => c.String(nullable: false));
        }
    }
}
