using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1.Models
{
    public class Purchases
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Code_book { get; set; }
        public DateTime? Data_order { get; set; }
        public int Code_delivery { get; set; }
        public bool? Type_purchase { get; set; }
        public decimal? Cost { get; set; }
        public int? Amount { get; set; }
        public int Code_purchase { get; set; }
    }
}
