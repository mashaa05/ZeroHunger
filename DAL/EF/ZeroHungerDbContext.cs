using System;
using System.Collections.Generic;
using DAL.EF.Tables;
using Microsoft.EntityFrameworkCore;

namespace DAL.EF;

public partial class ZeroHungerDbContext : DbContext
{
    public ZeroHungerDbContext()
    {
    }

    public ZeroHungerDbContext(DbContextOptions<ZeroHungerDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CollectRequest> CollectRequests { get; set; }

    public virtual DbSet<CollectionDetail> CollectionDetails { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Restaurant> Restaurants { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=DbConn");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CollectRequest>(entity =>
        {
            entity.HasKey(e => e.CId);

            entity.Property(e => e.CId).HasColumnName("C_Id");
            entity.Property(e => e.CollectedAt)
                .HasColumnType("datetime")
                .HasColumnName("collectedAt");
            entity.Property(e => e.CompletedAt)
                .HasColumnType("datetime")
                .HasColumnName("completedAt");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.EmpId).HasColumnName("Emp_Id");
            entity.Property(e => e.OrderStatus).HasColumnName("order_status");
            entity.Property(e => e.RestId).HasColumnName("Rest_Id");
            entity.Property(e => e.Time)
                .HasColumnType("datetime")
                .HasColumnName("time");

            entity.HasOne(d => d.Emp).WithMany(p => p.CollectRequests)
                .HasForeignKey(d => d.EmpId)
                .HasConstraintName("FK_CollectRequests_Employee");

            entity.HasOne(d => d.Rest).WithMany(p => p.CollectRequests)
                .HasForeignKey(d => d.RestId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CollectRequests_Restaurants");
        });

        modelBuilder.Entity<CollectionDetail>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CId).HasColumnName("C_Id");
            entity.Property(e => e.FoodName).HasMaxLength(50);

            entity.HasOne(d => d.CIdNavigation).WithMany(p => p.CollectionDetails)
                .HasForeignKey(d => d.CId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CollectionDetails_CollectRequests");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmpId);

            entity.ToTable("Employee");

            entity.Property(e => e.EmpId).HasColumnName("Emp_Id");
            entity.Property(e => e.EmpName)
                .HasMaxLength(50)
                .HasColumnName("Emp_Name");
        });

        modelBuilder.Entity<Restaurant>(entity =>
        {
            entity.HasKey(e => e.RestId);

            entity.Property(e => e.RestId).HasColumnName("Rest_Id");
            entity.Property(e => e.RestAddress).HasMaxLength(50);
            entity.Property(e => e.RestName).HasMaxLength(50);
            entity.Property(e => e.RestPhn).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
