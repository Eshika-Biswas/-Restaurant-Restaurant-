using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Model
{
    public class Payment
    {

        [Key]
        public int PaymentId { get; set; }

        [Required(ErrorMessage = "ReservationId is required")]
        public int ReservationId { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "AmountPaid must be a positive value")]
        public decimal AmountPaid { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Payment method cannot exceed 50 characters")]
        public string PaymentMethod { get; set; }  // Cash, Card, Online

        [Required]
        [StringLength(20)]
        public string Status { get; set; }  // Success / Failed / Refunded
    }
}
