namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitDb : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Decorations",
                c => new
                    {
                        DecorationId = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 50),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.DecorationId);
            
            CreateTable(
                "dbo.Halfdayslots",
                c => new
                    {
                        SlotId = c.Int(nullable: false, identity: true),
                        SlotName = c.String(nullable: false, maxLength: 50),
                        StartTime = c.Time(nullable: false, precision: 7),
                        EndTime = c.Time(nullable: false, precision: 7),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.SlotId);
            
            CreateTable(
                "dbo.Payments",
                c => new
                    {
                        PaymentId = c.Int(nullable: false, identity: true),
                        ReservationId = c.Int(nullable: false),
                        AmountPaid = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PaymentMethod = c.String(nullable: false, maxLength: 50),
                        Status = c.String(nullable: false, maxLength: 20),
                    })
                .PrimaryKey(t => t.PaymentId);
            
            CreateTable(
                "dbo.ReservationDecorations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ReservationId = c.Int(nullable: false),
                        DecorationId = c.Int(nullable: false),
                        CustomNote = c.String(maxLength: 255),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Reservations",
                c => new
                    {
                        ReservationId = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        ReservationType = c.String(nullable: false, maxLength: 20),
                        StartTime = c.DateTime(nullable: false),
                        EndTime = c.DateTime(nullable: false),
                        SlotId = c.Int(nullable: false),
                        Status = c.String(nullable: false, maxLength: 20),
                        TotalAmount = c.Int(nullable: false),
                        PaymentStatus = c.String(nullable: false, maxLength: 20),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ReservationId);
            
            CreateTable(
                "dbo.ReservationSeats",
                c => new
                    {
                        SeatId = c.Int(nullable: false, identity: true),
                        ReservationId = c.Int(nullable: false),
                        SeatsBooked = c.Int(nullable: false),
                        PricePerSeat = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.SeatId);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        UserId = c.Int(nullable: false, identity: true),
                        FullName = c.String(nullable: false, maxLength: 50),
                        Email = c.String(nullable: false, maxLength: 50),
                        Phone = c.String(nullable: false, maxLength: 20),
                        PasswordHash = c.String(nullable: false, maxLength: 100),
                        Role = c.String(nullable: false, maxLength: 255),
                    })
                .PrimaryKey(t => t.UserId);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Users");
            DropTable("dbo.ReservationSeats");
            DropTable("dbo.Reservations");
            DropTable("dbo.ReservationDecorations");
            DropTable("dbo.Payments");
            DropTable("dbo.Halfdayslots");
            DropTable("dbo.Decorations");
        }
    }
}
