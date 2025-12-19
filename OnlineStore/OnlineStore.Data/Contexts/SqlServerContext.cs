using Microsoft.EntityFrameworkCore;
using OnlineStore.Data.Models.SqlServer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Data.Contexts
{
    public class SqlServerContext : DbContext
    {
        public SqlServerContext(DbContextOptions<SqlServerContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Log> Logs { get; set; }

        // model relacyjny wysraczą relacje w encjach
        // mode obiektowy w dbcontext
        // model relacyjno=obiektowy tu i tu, więc dla przjrzytosci dodamy i relacje tutaj
        // dla modelu relacyjnego, chociaz u nas i tak musielismy zrobic
        // zeby usunac cascadowe nadmiarowe usuwanie, bo robiły się petle

        // Relacje są już zdefiniowane w modelach (FK + navigation properties),jednak dodaję
        // konfigurację również tutaj, aby zachować spójność z pozostałymi typami baz danych i
        // ułatwić porównanie mapowań. W modelu obiektowo-relacyjnym i tak będziemy musieli jawnie
        // konfigurować relacje w OnModelCreating — inaczej EF utworzy klasyczny model relacyjny.


        // W realcjach wyłączono nadmiarowe kaskadowe usuwanie,
        // aby uniknąć błędu "multiple cascade paths"
        // Dodatkowo ustawiono w OnModelCreating ograniczenia długości.

        // Relacje są zdefiniowane w modelach (navigation properties),
        // aby móc korzystać z list i obiektów w kodzie.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // RELACJE
            // User
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Addresses)
                .WithOne(a => a.User)
                .HasForeignKey(a => a.UserId);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Orders)
                .WithOne(o => o.User)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Carts)
                .WithOne(c => c.User)
                .HasForeignKey(c => c.UserId);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Logs)
                .WithOne(l => l.User)
                .HasForeignKey(l => l.UserId);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Reviews)
                .WithOne(r => r.User)
                .HasForeignKey(r => r.UserId);

            // Product
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Brand)
                .WithMany(b => b.Products)
                .HasForeignKey(p => p.BrandId);

            modelBuilder.Entity<Product>()
                .HasMany(p => p.Variants)
                .WithOne(v => v.Product)
                .HasForeignKey(v => v.ProductId);

            modelBuilder.Entity<Product>()
                .HasMany(p => p.Reviews)
                .WithOne(r => r.Product)
                .HasForeignKey(r => r.ProductId);

            modelBuilder.Entity<Product>()
                .HasMany(p => p.OrderItems)
                .WithOne(oi => oi.Product)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasMany(p => p.CartItems)
                .WithOne(ci => ci.Product)
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // ProductVariant
            modelBuilder.Entity<ProductVariant>()
                .HasMany(v => v.OrderItems)
                .WithOne(oi => oi.ProductVariant)
                .HasForeignKey(oi => oi.ProductVariantId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProductVariant>()
                .HasMany(v => v.CartItems)
                .WithOne(ci => ci.ProductVariant)
                .HasForeignKey(ci => ci.ProductVariantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Order
            modelBuilder.Entity<Order>()
                .HasMany(o => o.OrderItems)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId);

            modelBuilder.Entity<Address>()
                .HasMany(a => a.Orders)
                .WithOne(o => o.Address)
                .HasForeignKey(o => o.AddressId)
                .OnDelete(DeleteBehavior.Restrict);

            // Cart
            modelBuilder.Entity<Cart>()
                .HasMany(c => c.CartItems)
                .WithOne(ci => ci.Cart)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Restrict);



            // OGRANICZENIA DŁUGOŚCI PÓL
            // USER
            modelBuilder.Entity<User>()
                .Property(u => u.FirstName)
                .HasMaxLength(50);

            modelBuilder.Entity<User>()
                .Property(u => u.LastName)
                .HasMaxLength(50);

            modelBuilder.Entity<User>()
                .Property(u => u.Email)
                .HasMaxLength(100);

            modelBuilder.Entity<User>()
                .Property(u => u.PasswordHash)
                .HasMaxLength(200);

            //ROLE
            modelBuilder.Entity<Role>()
                .Property(r => r.Name)
                .HasMaxLength(50);

            // ADDRESS
            modelBuilder.Entity<Address>()
                .Property(a => a.City)
                .HasMaxLength(50);

            modelBuilder.Entity<Address>()
                .Property(a => a.Street)
                .HasMaxLength(100);

            modelBuilder.Entity<Address>()
                .Property(a => a.PostalCode)
                .HasMaxLength(10);

            modelBuilder.Entity<Address>()
                .Property(a => a.Country)
                .HasMaxLength(50);

            modelBuilder.Entity<Address>()
                .Property(a => a.AddressType)
                .HasMaxLength(20);

            // PRODUCT
            modelBuilder.Entity<Product>()
                .Property(p => p.Name)
                .HasMaxLength(100);

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Product>()
                .Property(p => p.Description)
                .HasMaxLength(500);

            //CATEGORY
            modelBuilder.Entity<Category>()
                .Property(c => c.Name)
                .HasMaxLength(100);

            //BRAND
            modelBuilder.Entity<Brand>()
                .Property(b => b.Name)
                .HasMaxLength(100);

            // PRODUCT VARIANT
            modelBuilder.Entity<ProductVariant>()
                .Property(v => v.Name)
                .HasMaxLength(50);

            modelBuilder.Entity<ProductVariant>()
                .Property(v => v.Code)
                .HasMaxLength(30);

            modelBuilder.Entity<ProductVariant>()
                .Property(v => v.Price)
                .HasPrecision(10, 2);

            // REVIEW
            modelBuilder.Entity<Review>()
                .Property(r => r.Comment)
                .HasMaxLength(500);

            // LOG
            modelBuilder.Entity<Log>()
                .Property(l => l.Action)
                .HasMaxLength(200);

            // ORDER
            modelBuilder.Entity<Order>()
                .Property(o => o.Status)
                .HasMaxLength(30);

            modelBuilder.Entity<Order>()
                .Property(o => o.OrderNumber)
                .HasMaxLength(50);

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(10, 2);

            // ORDER ITEM
            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.UnitPrice)
                .HasPrecision(10, 2);

            // DODANIE INDEXU
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Price);
        }

    }

}