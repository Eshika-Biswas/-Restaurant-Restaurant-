using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Model
{
   public class Decorations
    {
        [Key]
        public int DecorationId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }  // Flower & Candle / Birthday / Wedding

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be a positive value")]
        public decimal Price { get; set; } = 1000.00M;  // Default 1000.00
    }
}
