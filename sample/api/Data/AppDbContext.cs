using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using sample.api.Models;

namespace sample.api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

        public DbSet<TaskItem> Tasks => Set<TaskItem>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Person> people => Set<Person>();
        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Person>(entity =>
            {
                entity.ToTable("people"); // نام جدول
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Name).HasColumnName("Name");
                entity.Property(e => e.Price).HasColumnName("Price");
            });
            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("order");
                entity.Property(e=>e.Id).HasColumnName("Id");
                entity.Property(e=>e.ProductName).HasColumnName("ProductName");
                entity.Property(e => e.Price).HasColumnName("Price");
                entity.Property(e=>e.PersonId).HasColumnName("Person_Id");
            });

            modelBuilder.Entity<Order>()
                .HasOne(o=>o.Person)
                .WithMany(p=>p.Orders)
                .HasForeignKey(o => o.PersonId)
                .OnDelete(DeleteBehavior.Cascade);
        
        }
    }
    
}
