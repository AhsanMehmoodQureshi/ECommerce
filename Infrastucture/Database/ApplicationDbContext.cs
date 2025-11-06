using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastucture.Database
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Define your tables here as DbSet<TEntity>
        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<Review> Reviews { get; set; }
        // Optional: Configure model behavior
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Convert enum to string for Role property
            modelBuilder.Entity<AppUser>()
                .Property(p => p.Role)
                .HasConversion<string>();
            // Ignore AddedBy in AppUser only
            modelBuilder.Entity<AppUser>()
                .Ignore(u => u.AddedBy);
            // Add other configurations here if needed
            // modelBuilder.Entity<Product>().Property(p => p.Name).IsRequired();
            base.OnModelCreating(modelBuilder); // Call only once, and at the end
            // Fluent API configurations (optional)
            // Configure the one-to-many relationship

            modelBuilder.Entity<Product>()
                .HasMany(p => p.Images)
                .WithOne(pi => pi.Product)
                .HasForeignKey(pi => pi.ProductId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete images if product is deleted
           
            modelBuilder.Entity<Payment>()
                .Property(p => p.PaymentStatus)
                .HasConversion<string>();

            modelBuilder.Entity<Payment>()
                .Property(p => p.PaymentMethod)
                .HasConversion<string>();

            modelBuilder.Entity<Payment>()
                .HasIndex(p => p.OrderId)
                .IsUnique();
            modelBuilder.Entity<Payment>()
                .HasIndex(p => p.TransactionId)
                .IsUnique();
            // modelBuilder.Entity<Product>().Property(p => p.Name).IsRequired();
        }
    }
}
