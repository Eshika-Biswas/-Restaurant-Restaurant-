using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Model
{
    public class Halfdayslots
    {
        [Key]
        public int SlotId { get; set; }

        [Required]
        [StringLength(50)]
        public string SlotName { get; set; }  // Morning / Afternoon / Evening

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be a positive value")]
        public decimal Price { get; set; } = 6000.00M;  // Default 6000.00
    }
}
