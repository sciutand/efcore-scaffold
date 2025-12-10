using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Postgres.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Bad> Bads { get; set; }

    public virtual DbSet<Good> Goods { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql("Name=ConnectionStrings:Default");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bad>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Bad_pkey");

            entity.ToTable("Bad");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Foo)
                .HasDefaultValue(0)
                .HasColumnName("foo");
        });

        modelBuilder.Entity<Good>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Good_pkey");

            entity.ToTable("Good");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Foo)
                .HasDefaultValue(0)
                .HasColumnName("foo");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
