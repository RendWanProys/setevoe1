using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab1.Models;

public partial class Deliveries
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Code_delivery { get; set; }
    public string? Name_delivery { get; set; }
    public string? Name_company {  get; set; }
    public string? Addres { get; set; }
    public decimal? Phone { get; set; }
    public string? INN { get; set; }
}
