namespace School.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class f1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DataSchcools", "Yse", c => c.Boolean(nullable: false));
            AddColumn("dbo.DataSchcools", "No", c => c.Boolean(nullable: false));
            DropColumn("dbo.DataSchcools", "YseNo");
        }
        
        public override void Down()
        {
            AddColumn("dbo.DataSchcools", "YseNo", c => c.Boolean(nullable: false));
            DropColumn("dbo.DataSchcools", "No");
            DropColumn("dbo.DataSchcools", "Yse");
        }
    }
}
