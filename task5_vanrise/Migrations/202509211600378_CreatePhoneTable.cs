namespace task5_vanrise.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreatePhoneTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Phones",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Number = c.String(nullable: false),
                        DeviceId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Devices", t => t.DeviceId, cascadeDelete: true)
                .Index(t => t.DeviceId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Phones", "DeviceId", "dbo.Devices");
            DropIndex("dbo.Phones", new[] { "DeviceId" });
            DropTable("dbo.Phones");
        }
    }
}
