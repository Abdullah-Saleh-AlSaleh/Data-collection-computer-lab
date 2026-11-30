namespace School.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class m2 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.DataSchcools", "NumberClasses", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.DataSchcools", "NumberClasses", c => c.String(nullable: false));
        }
    }
}
