namespace TravelTripProje.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class IletisimStringUpdate : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Iletisims", "AdSoyad", c => c.String());
            AlterColumn("dbo.Iletisims", "Mail", c => c.String());
            AlterColumn("dbo.Iletisims", "Konu", c => c.String());
            AlterColumn("dbo.Iletisims", "Mesaj", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Iletisims", "Mesaj", c => c.Int(nullable: false));
            AlterColumn("dbo.Iletisims", "Konu", c => c.Int(nullable: false));
            AlterColumn("dbo.Iletisims", "Mail", c => c.Int(nullable: false));
            AlterColumn("dbo.Iletisims", "AdSoyad", c => c.Int(nullable: false));
        }
    }
}
