using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace sgp_api.Models;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<Invoice> Invoices { get; set; }
    public virtual DbSet<InvoiceFile> InvoiceFiles { get; set; }

    public virtual DbSet<InvoiceStatus> InvoiceStatuses { get; set; }

    public virtual DbSet<LastSequenceReset> LastSequenceResets { get; set; }

    public virtual DbSet<MeasurementUnit> MeasurementUnits { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Productimage> Productimages { get; set; }

    public virtual DbSet<Provider> Providers { get; set; }

    public virtual DbSet<ProviderProduct> ProviderProducts { get; set; }

    public virtual DbSet<PurchaseOrder> PurchaseOrders { get; set; }

    public virtual DbSet<PurchaseOrderProduct> PurchaseOrderProducts { get; set; }

    public virtual DbSet<PurchaseStatus> PurchaseStatuses { get; set; }

    public virtual DbSet<Role> Roles { get; set; }



    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("company_pkey");
            entity.ToTable("company", "dbo");

            entity.Property(e => e.Id)
              .HasDefaultValueSql("nextval('company_company_id_seq'::regclass)")
              .HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .HasColumnName("address");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
            entity.Property(e => e.Phone)
                .HasMaxLength(100)
                .HasColumnName("phone");
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.InvoiceId).HasName("invoices_pkey");

            entity.ToTable("invoices", "dbo");

            entity.Property(e => e.InvoiceId)
                .HasDefaultValueSql("nextval('invoices_invoice_id_seq'::regclass)")
                .HasColumnName("invoice_id");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.Balance)
                .HasPrecision(10, 2)
                .HasColumnName("balance");
            entity.Property(e => e.InvoiceDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("invoice_date");
            entity.Property(e => e.InvoiceNumber)
                .HasMaxLength(50)
                .HasColumnName("invoice_number");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.PurchaseOrderId).HasColumnName("purchase_order_id");
            entity.Property(e => e.StatusId).HasColumnName("status_id");

            entity.HasOne(d => d.PurchaseOrder).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.PurchaseOrderId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("invoices_purchase_order_id_fkey");

            entity.HasOne(d => d.Status).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("invoices_status_id_fkey");

            // Configuración de la relación con InvoiceFile
            entity.HasMany(d => d.InvoiceFiles)
                .WithOne(f => f.Invoice)
                .HasForeignKey(f => f.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<InvoiceFile>(entity =>
        {
            entity.HasKey(e => e.InvoiceFileId).HasName("invoice_files_pkey");

            entity.ToTable("invoice_files", "dbo");

            entity.Property(e => e.InvoiceFileId)
                .HasDefaultValueSql("nextval('invoice_files_invoice_file_id_seq'::regclass)")
                .HasColumnName("invoice_file_id");
            entity.Property(e => e.InvoiceId).HasColumnName("invoice_id");
            entity.Property(e => e.FileUrl)
                .IsRequired()
                .HasMaxLength(500)
                .HasColumnName("file_url");
            entity.Property(e => e.FileType)
                .HasMaxLength(100)
                .HasColumnName("file_type");
            entity.Property(e => e.FileName)
                .HasMaxLength(255)
                .HasColumnName("file_name");
            entity.Property(e => e.UploadDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("upload_date");

            entity.HasOne(d => d.Invoice).WithMany(p => p.InvoiceFiles)
                .HasForeignKey(d => d.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("invoice_files_invoice_id_fkey");
        });





        modelBuilder.Entity<InvoiceStatus>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("invoice_status_pkey");

            entity.ToTable("invoice_status", "dbo");

            entity.HasIndex(e => e.StatusName, "invoice_status_status_name_key").IsUnique();

            entity.Property(e => e.StatusId)
                .HasDefaultValueSql("nextval('invoice_status_status_id_seq'::regclass)")
                .HasColumnName("status_id");
            entity.Property(e => e.Active)
                .HasDefaultValue(true)
                .HasColumnName("active");
            entity.Property(e => e.StatusName)
                .HasMaxLength(100)
                .HasColumnName("status_name");
        });

        modelBuilder.Entity<LastSequenceReset>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("last_sequence_reset", "dbo");

            entity.Property(e => e.LastResetDate).HasColumnName("last_reset_date");
        });

        modelBuilder.Entity<MeasurementUnit>(entity =>
        {
            entity.HasKey(e => e.UnitId).HasName("measurement_units_pkey");

            entity.ToTable("measurement_units", "dbo");

            entity.HasIndex(e => e.UnitName, "measurement_units_unit_name_key").IsUnique();

            entity.HasIndex(e => e.UnitSymbol, "measurement_units_unit_symbol_key").IsUnique();

            entity.Property(e => e.UnitId)
                .HasDefaultValueSql("nextval('measurement_units_unit_id_seq'::regclass)")
                .HasColumnName("unit_id");
            entity.Property(e => e.Active)
                .HasDefaultValue(true)
                .HasColumnName("active");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
            entity.Property(e => e.UnitName)
                .HasMaxLength(100)
                .HasColumnName("unit_name");
            entity.Property(e => e.UnitSymbol)
                .HasMaxLength(20)
                .HasColumnName("unit_symbol");
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.PermissionId).HasName("permissions_pkey");

            entity.ToTable("permissions", "dbo");

            entity.HasIndex(e => e.PermissionName, "permissions_permission_name_key").IsUnique();

            entity.Property(e => e.PermissionId)
                .HasDefaultValueSql("nextval('permissions_permission_id_seq'::regclass)")
                .HasColumnName("permission_id");
            entity.Property(e => e.Active)
                .HasDefaultValue(true)
                .HasColumnName("active");
            entity.Property(e => e.PermissionName)
                .HasMaxLength(255)
                .HasColumnName("permission_name");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("products_pkey");

            entity.ToTable("products", "dbo");

            entity.Property(e => e.ProductId)
                .HasDefaultValueSql("nextval('products_product_id_seq'::regclass)")
                .HasColumnName("product_id");
            entity.Property(e => e.Active)
                .HasDefaultValue(true)
                .HasColumnName("active");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.ProductName)
                .HasMaxLength(255)
                .HasColumnName("product_name");
        });

        modelBuilder.Entity<Productimage>(entity =>
        {
            entity.HasKey(e => e.Productimageid).HasName("productimages_pkey");

            entity.ToTable("productimages", "dbo");

            entity.HasIndex(e => e.Productid, "idx_productimages_productid");

            entity.Property(e => e.Productimageid)
                .HasDefaultValueSql("nextval('productimages_productimageid_seq'::regclass)")
                .HasColumnName("productimageid");
            entity.Property(e => e.Imageurl).HasColumnName("imageurl");
            entity.Property(e => e.Productid).HasColumnName("productid");

            entity.HasOne(d => d.Product).WithMany(p => p.Productimages)
                .HasForeignKey(d => d.Productid)
                .HasConstraintName("fk_product");
        });

        modelBuilder.Entity<Provider>(entity =>
        {
            entity.HasKey(e => e.ProviderId).HasName("providers_pkey");

            entity.ToTable("providers", "dbo");

            entity.Property(e => e.ProviderId)
                .HasDefaultValueSql("nextval('providers_provider_id_seq'::regclass)")
                .HasColumnName("provider_id");
            entity.Property(e => e.Active)
                .HasDefaultValue(true)
                .HasColumnName("active");
            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .HasColumnName("address");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.Phone)
                .HasMaxLength(100)
                .HasColumnName("phone");
            entity.Property(e => e.ProviderName)
                .HasMaxLength(255)
                .HasColumnName("provider_name");
            entity.Property(e => e.Ruc)
                .HasMaxLength(255)
                .HasColumnName("ruc");
        });

        modelBuilder.Entity<ProviderProduct>(entity =>
        {
            entity.HasKey(e => e.ProviderProductId).HasName("provider_products_pkey");

            entity.ToTable("provider_products", "dbo");

            entity.HasIndex(e => new { e.ProductId, e.ProviderId }, "provider_products_unique").IsUnique();

            entity.Property(e => e.ProviderProductId)
                .HasDefaultValueSql("nextval('provider_products_provider_product_id_seq'::regclass)")
                .HasColumnName("provider_product_id");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.ProviderId).HasColumnName("provider_id");
            entity.Property(e => e.UnitId).HasColumnName("unit_id");

            entity.HasOne(d => d.Product).WithMany(p => p.ProviderProducts)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("provider_products_product_id_fkey");

            entity.HasOne(d => d.Provider).WithMany(p => p.ProviderProducts)
                .HasForeignKey(d => d.ProviderId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("provider_products_provider_id_fkey");

            entity.HasOne(d => d.Unit).WithMany(p => p.ProviderProducts)
                .HasForeignKey(d => d.UnitId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("provider_products_unit_id_fkey");
        });

        modelBuilder.Entity<PurchaseOrder>(entity =>
        {
            entity.HasKey(e => e.PurchaseOrderId).HasName("purchase_orders_pkey");

            entity.ToTable("purchase_orders", "dbo");
            entity.ToTable(tb => tb.HasTrigger("update_order_number_on_approval"));
            entity.HasIndex(e => e.OrderNumber, "purchase_orders_order_number_key").IsUnique();

            entity.Property(e => e.PurchaseOrderId)
                .HasDefaultValueSql("nextval('purchase_orders_purchase_order_id_seq'::regclass)")
                .HasColumnName("purchase_order_id");
            entity.Property(e => e.Active)
                .HasDefaultValue(true)
                .HasColumnName("active");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.Approved)
                .HasDefaultValue(false)
                .HasColumnName("approved");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.OrderNumber)
                .HasMaxLength(50)
                .HasColumnName("order_number");
            entity.Property(e => e.ProviderId).HasColumnName("provider_id");
            entity.Property(e => e.PurchaseDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("purchase_date");
            entity.Property(e => e.StatusId)
                .HasDefaultValue(2)
                .HasColumnName("status_id");

            entity.HasOne(d => d.Provider).WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.ProviderId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("purchase_orders_provider_id_fkey");

            entity.HasOne(d => d.Status).WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("purchase_orders_status_id_fkey");
        });

        modelBuilder.Entity<PurchaseOrderProduct>(entity =>
        {
            entity.HasKey(e => new { e.PurchaseOrderId, e.ProviderProductId }).HasName("purchase_order_products_pkey");

            entity.ToTable("purchase_order_products", "dbo");

            entity.Property(e => e.PurchaseOrderId).HasColumnName("purchase_order_id");
            entity.Property(e => e.ProviderProductId).HasColumnName("provider_product_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");

            entity.HasOne(d => d.ProviderProduct).WithMany(p => p.PurchaseOrderProducts)
                .HasForeignKey(d => d.ProviderProductId)
                .HasConstraintName("purchase_order_products_provider_product_id_fkey");

            entity.HasOne(d => d.PurchaseOrder).WithMany(p => p.PurchaseOrderProducts)
                .HasForeignKey(d => d.PurchaseOrderId)
                .HasConstraintName("purchase_order_products_purchase_order_id_fkey");
        });

        modelBuilder.Entity<PurchaseStatus>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("purchase_status_pkey");

            entity.ToTable("purchase_status", "dbo");

            entity.HasIndex(e => e.StatusName, "purchase_status_status_name_key").IsUnique();

            entity.Property(e => e.StatusId)
                .HasDefaultValueSql("nextval('purchase_status_status_id_seq'::regclass)")
                .HasColumnName("status_id");
            entity.Property(e => e.Active)
                .HasDefaultValue(true)
                .HasColumnName("active");
            entity.Property(e => e.StatusName)
                .HasMaxLength(150)
                .HasColumnName("status_name");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("roles_pkey");

            entity.ToTable("roles", "dbo");

            entity.HasIndex(e => e.RoleName, "roles_role_name_key").IsUnique();

            entity.Property(e => e.RoleId)
                .HasDefaultValueSql("nextval('roles_role_id_seq'::regclass)")
                .HasColumnName("role_id");
            entity.Property(e => e.Active)
                .HasDefaultValue(true)
                .HasColumnName("active");
            entity.Property(e => e.RoleName)
                .HasMaxLength(255)
                .HasColumnName("role_name");

            entity.HasMany(d => d.Permissions).WithMany(p => p.Roles)
                .UsingEntity<Dictionary<string, object>>(
                    "RolePermission",
                    r => r.HasOne<Permission>().WithMany()
                        .HasForeignKey("PermissionId")
                        .HasConstraintName("role_permissions_permission_id_fkey"),
                    l => l.HasOne<Role>().WithMany()
                        .HasForeignKey("RoleId")
                        .HasConstraintName("role_permissions_role_id_fkey"),
                    j =>
                    {
                        j.HasKey("RoleId", "PermissionId").HasName("role_permissions_pkey");
                        j.ToTable("role_permissions", "dbo");
                        j.IndexerProperty<int>("RoleId").HasColumnName("role_id");
                        j.IndexerProperty<int>("PermissionId").HasColumnName("permission_id");
                    });
        });
        modelBuilder.HasSequence("order_seq", "dbo");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
