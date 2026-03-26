using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Maaker.Data;

public partial class MaakerDbContext : DbContext
{
    public MaakerDbContext()
    {
    }
    public MaakerDbContext(DbContextOptions<MaakerDbContext> options)
        : base(options)
    {
    }
    public virtual DbSet<User> Users { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}