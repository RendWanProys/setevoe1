using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1.Models
{
    public class Books
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Code_book { get; set; }
        public string? Title_book { get; set; }
        public int Code_author { get; set; }
        public int? Pages { get; set; }
        public int Code_publish { get; set; }
    }
}
