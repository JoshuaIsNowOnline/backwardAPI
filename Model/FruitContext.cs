using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace 水果練習.Model;

public partial class FruitContext : DbContext
{
    public FruitContext(DbContextOptions<FruitContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cart> Cart { get; set; }

    public virtual DbSet<Fruit> Fruit { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cart>(entity =>
        {
            entity.Property(e => e.CartId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.FruitId)
                .HasMaxLength(10)
                .IsFixedLength();

            entity.HasOne(d => d.Fruit).WithMany(p => p.Cart)
                .HasForeignKey(d => d.FruitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cart_Fruit");
        });

        modelBuilder.Entity<Fruit>(entity =>
        {
            entity.Property(e => e.Id)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
