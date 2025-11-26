using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab1.Models;

public partial class Publisher_house
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Code_publish { get; set; }
    public string? Publish { get; set; }
    public string? City {  get; set; }
}
