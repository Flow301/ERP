using ERP.Domain.Entities;
using ERP.Infraestructure.Data.Seed;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infraestructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Category { get; set; }
    public DbSet<CreditCard> CreditCard { get; set; }
    public DbSet<Customer> Customer { get; set; }
    public DbSet<Invoice> Invoice { get; set; }
    public DbSet<InvoiceItem> InvoiceItem { get; set; }
    public DbSet<InvoiceStatus> InvoiceStatus { get; set; }
    public DbSet<PaymentType> PaymentType { get; set; }
    public DbSet<Product> Product { get; set; }
    public DbSet<ProductSupplier> ProductSupplier { get; set; }
    public DbSet<Province> Province { get; set; }
    public DbSet<Role> Role { get; set; }
    public DbSet<Supplier> Supplier { get; set; }
    public DbSet<Tax> Tax { get; set; }
    public DbSet<User> User { get; set; }
    public DbSet<Warehouse> Warehouse { get; set; }



    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Category 
        modelBuilder.Entity<Category>(entity =>
        {

            entity.HasKey(e => e.IdCategory);
            entity.HasIndex(e => e.CategoryName);
            entity.Property(e => e.IdCategory).ValueGeneratedNever();
            entity.Property(e => e.CategoryName).HasMaxLength(80);
        });

        // CreditCard 
        modelBuilder.Entity<CreditCard>(entity =>
        {

            entity.HasKey(e => e.IdCreditCard);
            entity.HasIndex(e => e.CreditCardName).IsUnique();
            entity.Property(e => e.IdCreditCard).ValueGeneratedNever();
            entity.Property(e => e.CreditCardName).HasMaxLength(50);
        });

        // Province 
        modelBuilder.Entity<Province>(entity =>
        {

            entity.HasKey(e => e.IdProvince);
            entity.HasIndex(e => e.ProvinceName).IsUnique();
            entity.Property(e => e.IdProvince).ValueGeneratedNever();
            entity.Property(e => e.ProvinceName).HasMaxLength(50);
        });

        // Customer 
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.IdCustomer);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.IdCustomer).HasMaxLength(15).IsFixedLength();
            entity.Property(e => e.FirstName).HasMaxLength(40);
            entity.Property(e => e.Surname).HasMaxLength(40);
            entity.Property(e => e.LastName).HasMaxLength(40);
            entity.Property(e => e.DateOfBirth).HasColumnType("date");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.HasOne(d => d.Province)
                .WithMany(p => p.Customers)
                .HasForeignKey(d => d.IdProvince)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // InvoiceStatus 
        modelBuilder.Entity<InvoiceStatus>(entity =>
        {

            entity.HasKey(e => e.IdInvoiceStatus);
            entity.HasIndex(e => e.InvoiceStatusDescription).IsUnique();
            entity.Property(e => e.IdInvoiceStatus).ValueGeneratedNever();
            entity.Property(e => e.InvoiceStatusDescription).HasMaxLength(40);
        });

        // PaymentType 
        modelBuilder.Entity<PaymentType>(entity =>
        {
            entity.HasKey(e => e.IdPaymentType);
            entity.HasIndex(e => e.PaymentTypeDescription).IsUnique();
            entity.Property(e => e.IdPaymentType).ValueGeneratedNever();
            entity.Property(e => e.PaymentTypeDescription).HasMaxLength(40);
        });

        // Role 
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRole);
            entity.HasIndex(e => e.RoleName).IsUnique();
            entity.Property(e => e.IdRole).ValueGeneratedNever();
            entity.Property(e => e.RoleName).HasMaxLength(30);
        });

        // User 
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.IdUser);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.Login).IsUnique();
            entity.Property(e => e.IdUser).ValueGeneratedNever();
            entity.Property(e => e.Login).HasMaxLength(50);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.FullName).HasMaxLength(80);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Status).HasSentinel(true);

            entity.HasOne(d => d.Role)
                .WithMany(p => p.Users)
                .HasForeignKey(d => d.IdRole)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Invoice 
        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.IdInvoice);
            entity.Property(e => e.IdInvoice).ValueGeneratedNever();
            entity.Property(e => e.IdCustomer).HasMaxLength(15).IsFixedLength();
            entity.Property(e => e.CreditCardNumber).HasMaxLength(20);
            entity.Property(e => e.InvoiceDate).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Customer)
                .WithMany(p => p.Invoices)
                .HasForeignKey(d => d.IdCustomer)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.CreditCard)
                .WithMany(p => p.Invoices)
                .HasForeignKey(d => d.IdCreditCard);

            entity.HasOne(d => d.InvoiceStatus)
                .WithMany(p => p.Invoices)
                .HasForeignKey(d => d.IdInvoiceStatus)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.PaymentType)
                .WithMany(p => p.Invoices)
                .HasForeignKey(d => d.IdPaymentType)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.User)
                .WithMany(p => p.Invoices)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // WareHouse 
        modelBuilder.Entity<Warehouse>(entity =>
        {
            entity.HasKey(e => e.IdWarehouse);
            entity.HasIndex(e => e.WarehouseName).IsUnique();

            entity.Property(e => e.IdWarehouse).ValueGeneratedNever();
            entity.Property(e => e.WarehouseName).HasMaxLength(80);
            entity.Property(e => e.Address).HasMaxLength(120);
        });

        // Product 
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.IdProduct);
            entity.Property(e => e.IdProduct).ValueGeneratedNever();
            entity.Property(e => e.ProductName).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Image).HasMaxLength(50);
            entity.Property(e => e.InsertDate).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Status).HasSentinel(true);

            entity.HasOne(d => d.Category)
                .WithMany(p => p.Products)
                .HasForeignKey(d => d.IdCategory)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Warehouse)
                .WithMany(p => p.Products)
                .HasForeignKey(d => d.IdWarehouse)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Tax 
        modelBuilder.Entity<Tax>(entity =>
        {
            entity.HasKey(e => e.IdTax);
            entity.HasIndex(e => e.TaxName).IsUnique();
            entity.Property(e => e.IdTax).ValueGeneratedNever();
            entity.Property(e => e.TaxName).HasMaxLength(50);
            entity.Property(e => e.Percentage).HasColumnType("decimal(5, 2)");
        });

        // InvoiceItem
        modelBuilder.Entity<InvoiceItem>(entity =>
        {
            entity.HasKey(e => new { e.IdInvoice, e.LineNumber });

            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Invoice)
                .WithMany(p => p.InvoiceItems)
                .HasForeignKey(d => d.IdInvoice)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Product)
                .WithMany(p => p.InvoiceItems)
                .HasForeignKey(d => d.IdProduct)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Tax)
                .WithMany(p => p.InvoiceItems)
                .HasForeignKey(d => d.IdTax)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Supplier 
        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.IdSupplier);
            entity.HasIndex(e => e.LegalEntityNumber).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();

            entity.Property(e => e.IdSupplier).ValueGeneratedNever();
            entity.Property(e => e.SupplierName).HasMaxLength(100);
            entity.Property(e => e.LegalEntityNumber).HasMaxLength(30);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.Status).HasSentinel(true);
        });

        // ProductSupplier (Many-to-Many join table) 
        modelBuilder.Entity<ProductSupplier>(entity =>
        {
            entity.HasKey(e => new { e.IdProduct, e.IdSupplier });

            entity.HasOne(d => d.Product)
                .WithMany(p => p.ProductSuppliers)
                .HasForeignKey(d => d.IdProduct)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Supplier)
                .WithMany(p => p.ProductSuppliers)
                .HasForeignKey(d => d.IdSupplier)
                .OnDelete(DeleteBehavior.Restrict);
        });
        // ... al final de OnModelCreating:
        // Seed maestro de catálogos (HasData)
        modelBuilder.SeedCatalogs();


    }

}
