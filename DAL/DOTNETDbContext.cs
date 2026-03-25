using DAL.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DOTNETDbContext : DbContext
    {
    
        public DbSet<User> users { get; set; }
    
        public DbSet<Reservation> Reservations { get; set; }
    
        public DbSet<ReservationSeats> ReservationSeat { get; set; }
        public DbSet<Halfdayslots> Halfdayslot { get; set; }
    
        public DbSet<Decorations> Decoration { get; set; }
    
        public DbSet<ReservationDecorations> ReservationDecoration { get; set; }
    
        public DbSet<Payment> Payments { get; set; }
        // You can add a constructor to specify the connection string if needed
        public DOTNETDbContext() : base("name=YourConnectionString")
        {
        }

    }
}
