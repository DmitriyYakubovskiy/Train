using Microsoft.EntityFrameworkCore;
using OrderFlow.DataAccess.Entities;

namespace OrderFlow.DataAccess.Contexts;

public class ApplicationDbContext:DbContext
{
    public DbSet<ItemEntity> Items { get; set; }
    public DbSet<OrderEntity> Orders { get; set; }
    public DbSet<OrderItemEntity> OrderItems { get; set; }  

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ItemEntity>().ToTable("items");
        modelBuilder.Entity<OrderEntity>().ToTable("orders");
        modelBuilder.Entity<OrderItemEntity>().ToTable("order_items");

        modelBuilder.Entity<ItemEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name).IsRequired().HasColumnName("name").HasMaxLength(50);
            entity.Property(e => e.Description).IsRequired().HasColumnName("description").HasMaxLength(500);
            entity.Property(e=>e.Price).IsRequired().HasColumnName("price").HasPrecision(18, 2);
            entity.Property(e => e.StockQuantity).IsRequired().HasColumnName("stock_quantity");
            entity.Property(e => e.CreatedAt).IsRequired().HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).IsRequired().HasColumnName("updated_at");

            entity.ToTable("items", table =>
            {
                table.HasCheckConstraint(
                    "ck_items_price",
                    "price > 0");

                table.HasCheckConstraint(
                    "ck_items_stock_quantity",
                    "stock_quantity >= 0");
            });

        });

        modelBuilder.Entity<OrderEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.UserId).IsRequired().HasColumnName("user_id");
            entity.Property(e => e.CreatedAt).IsRequired().HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).IsRequired().HasColumnName("updated_at");
            entity.Property(e=>e.Status).IsRequired().HasColumnName("status");
        });

        modelBuilder.Entity<OrderItemEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Quantity).IsRequired().HasColumnName("quantity");
            entity.Property(e => e.Price).IsRequired().HasColumnName("price").HasPrecision(18, 2);
            entity.Property(e => e.CreatedAt).IsRequired().HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).IsRequired().HasColumnName("updated_at");
            entity.Property(e => e.OrderId).IsRequired().HasColumnName("order_id");
            entity.Property(e => e.ItemId).IsRequired().HasColumnName("item_id");


            entity.HasOne(io => io.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(io => io.Item)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.ItemId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable("order_items", table =>
            {
                table.HasCheckConstraint(
                    "ck_order_items_quantity",
                    "quantity > 0");

                table.HasCheckConstraint(
                    "ck_order_items_price",
                    "price > 0");
            });
        });

    }
}
