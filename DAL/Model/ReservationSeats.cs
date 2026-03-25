using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Model
{
    public class ReservationSeats
    {
        [Key]
        public int SeatId { get; set; }

        [Required]
        public int ReservationId { get; set; }

        [Required]
        [Range(2, 50, ErrorMessage = "Seats booked must be between 2 and 50")]
        public int SeatsBooked { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be a positive value")]
        public decimal PricePerSeat { get; set; } = 100.00M;
    }
}
