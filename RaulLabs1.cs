using System;
using System.Collections.Generic;
using Lab1.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab1;

public partial class RaulLabs1 : DbContext
{

    public virtual DbSet<Authors> Authors { get; set; }

    public virtual DbSet<Books> Books { get; set; }
    public virtual DbSet<Deliveries> Deliveries { get; set; }
    public virtual DbSet<Publisher_house> Publishing_house { get; set; }
    public virtual DbSet<Purchases> Purchases { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Data Source=TeacherPC;Initial Catalog=RaulEPT;User ID=user4;Password=user4;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

}
