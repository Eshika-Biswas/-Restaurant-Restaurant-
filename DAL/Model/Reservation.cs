using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Model
{
    public class Reservation
    {

        [Key]
        public int ReservationId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(20)]
        public string ReservationType { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        public int SlotId { get; set; }

        [Required]
        [StringLength(20, ErrorMessage = "Status cannot exceed 20 characters")]
        public string Status { get; set; } = "Completed";


        [Required(ErrorMessage = "Total amount is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Total amount must be a positive value")]
        public int TotalAmount { get; set; }

        [Required(ErrorMessage = "Payment status is required")]
        [StringLength(20, ErrorMessage = "Payment status cannot exceed 20 characters")]
        public string PaymentStatus { get; set; } = "paid";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
