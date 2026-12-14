////using ECommerce.Domain.Entities;
////using Microsoft.EntityFrameworkCore;

////namespace ECommerce.Infrastructure.Data;

////public class AppDbContext : DbContext
////{
////    public AppDbContext(DbContextOptions<AppDbContext> options)
////        : base(options)
////    {
////    }

////    public DbSet<Product> Products { get; set; }

////    public DbSet<Category> Categories { get; set; }

////    public DbSet<User> Users { get; set; }

////    public DbSet<Wishlist> Wishlists { get; set; }

////    protected override void OnModelCreating(ModelBuilder modelBuilder)
////    {
////        base.OnModelCreating(modelBuilder);

////        // Category configuration
////        modelBuilder.Entity<Category>(entity =>
////        {
////            entity.HasKey(c => c.CategoryId);

////            entity.Property(c => c.CategoryName)
////                  .IsRequired()
////                  .HasMaxLength(100);

////            entity.HasIndex(c => c.CategoryName)
////                  .IsUnique();

////            entity.Property(c => c.Description)
////                  .HasMaxLength(500);

////            entity.Property(c => c.IsActive)
////                  .HasDefaultValue(true);
////        });

////        // Product configuration
////        modelBuilder.Entity<Product>(entity =>
////        {
////            entity.HasKey(p => p.ProductId);

////            entity.Property(p => p.ProductName)
////                  .IsRequired()
////                  .HasMaxLength(150);
////            entity.Property(p => p.ImageUrl)
////                  .HasMaxLength(500)
////                  .IsRequired(false);

////            entity.Property(p => p.Description)
////                  .HasMaxLength(500);

////            entity.Property(p => p.Price)
////                  .HasPrecision(18, 2);

////            entity.Property(p => p.IsActive)
////                  .HasDefaultValue(true);

////            // One Category -> Many Products
////            entity.HasOne(p => p.Category)
////                  .WithMany(c => c.Products)
////                  .HasForeignKey(p => p.CategoryId)
////                  .OnDelete(DeleteBehavior.Restrict);
////        });


////        // User configuration
////        modelBuilder.Entity<User>(entity =>
////        {
////            entity.ToTable("Users");

////            entity.HasKey(u => u.UserId);

////            entity.Property(u => u.Name)
////                  .IsRequired()
////                  .HasMaxLength(100);

////            entity.Property(u => u.Email)
////                  .IsRequired()
////                  .HasMaxLength(256);

////            entity.HasIndex(u => u.Email)
////                  .IsUnique()
////                  .HasDatabaseName("UQ_Users_Email");

////            entity.Property(u => u.PasswordHash)
////                  .IsRequired()
////                  .HasMaxLength(500);

////            entity.Property(u => u.Role)
////                  .IsRequired()
////                  .HasMaxLength(20);

////            entity.Property(u => u.IsActive)
////                  .HasDefaultValue(true);
////        });

////    }
////}   



//using ECommerce.Domain.Entities;
//using Microsoft.EntityFrameworkCore;

//namespace ECommerce.Infrastructure.Data;

//public class AppDbContext : DbContext
//{
//    public AppDbContext(DbContextOptions<AppDbContext> options)
//        : base(options)
//    {
//    }

//    public DbSet<Product> Products { get; set; }

//    public DbSet<Category> Categories { get; set; }

//    public DbSet<User> Users { get; set; }

//    public DbSet<Wishlist> Wishlists { get; set; }

//    public DbSet<Cart> Carts { get; set; }

//    public DbSet<CartItem> CartItems { get; set; }

//    protected override void OnModelCreating(ModelBuilder modelBuilder)
//    {
//        base.OnModelCreating(modelBuilder);

//        // Category configuration
//        modelBuilder.Entity<Category>(entity =>
//        {
//            entity.HasKey(c => c.CategoryId);

//            entity.Property(c => c.CategoryName)
//                  .IsRequired()
//                  .HasMaxLength(100);

//            entity.HasIndex(c => c.CategoryName)
//                  .IsUnique();

//            entity.Property(c => c.Description)
//                  .HasMaxLength(500);

//            entity.Property(c => c.IsActive)
//                  .HasDefaultValue(true);
//        });

//        // Product configuration
//        modelBuilder.Entity<Product>(entity =>
//        {
//            entity.HasKey(p => p.ProductId);

//            entity.Property(p => p.ProductName)
//                  .IsRequired()
//                  .HasMaxLength(150);

//            entity.Property(p => p.ImageUrl)
//                  .HasMaxLength(500)
//                  .IsRequired(false);

//            entity.Property(p => p.Description)
//                  .HasMaxLength(500);

//            entity.Property(p => p.Price)
//                  .HasPrecision(18, 2);

//            entity.Property(p => p.IsActive)
//                  .HasDefaultValue(true);

//            // One Category -> Many Products
//            entity.HasOne(p => p.Category)
//                  .WithMany(c => c.Products)
//                  .HasForeignKey(p => p.CategoryId)
//                  .OnDelete(DeleteBehavior.Restrict);
//        });

//        // User configuration
//        modelBuilder.Entity<User>(entity =>
//        {
//            entity.ToTable("Users");

//            entity.HasKey(u => u.UserId);

//            entity.Property(u => u.Name)
//                  .IsRequired()
//                  .HasMaxLength(100);

//            entity.Property(u => u.Email)
//                  .IsRequired()
//                  .HasMaxLength(256);

//            entity.HasIndex(u => u.Email)
//                  .IsUnique()
//                  .HasDatabaseName("UQ_Users_Email");

//            entity.Property(u => u.PasswordHash)
//                  .IsRequired()
//                  .HasMaxLength(500);

//            entity.Property(u => u.Role)
//                  .IsRequired()
//                  .HasMaxLength(20);

//            entity.Property(u => u.IsActive)
//                  .HasDefaultValue(true);
//        });

//        // Wishlist configuration
//        modelBuilder.Entity<Wishlist>(entity =>
//        {
//            entity.ToTable("Wishlists");

//            entity.HasKey(w => w.WishlistId);

//            entity.Property(w => w.AddedAt)
//                  .HasDefaultValueSql("GETDATE()");

//            entity.HasIndex(w => new { w.UserId, w.ProductId })
//                  .IsUnique()
//                  .HasDatabaseName("UQ_Wishlists_User_Product");

//            // One User -> Many Wishlist Items
//            entity.HasOne(w => w.User)
//                  .WithMany()
//                  .HasForeignKey(w => w.UserId)
//                  .OnDelete(DeleteBehavior.Restrict);

//            // One Product -> Many Wishlist Items
//            entity.HasOne(w => w.Product)
//                  .WithMany()
//                  .HasForeignKey(w => w.ProductId)
//                  .OnDelete(DeleteBehavior.Restrict);
//        });
//    });

//// Cart configuration
//modelBuilder.Entity<Cart>(entity =>
//{
//    entity.ToTable("Carts");

//    entity.HasKey(c => c.CartId);

//    entity.HasIndex(c => c.UserId)
//          .IsUnique()
//          .HasDatabaseName("UQ_Carts_UserId");

//    entity.HasOne(c => c.User)
//          .WithOne()
//          .HasForeignKey<Cart>(c => c.UserId)
//          .OnDelete(DeleteBehavior.Restrict);
//});

//// CartItem configuration
//modelBuilder.Entity<CartItem>(entity =>
//{
//    entity.ToTable("CartItems");

//    entity.HasKey(ci => ci.CartItemId);

//    entity.HasIndex(ci => new { ci.CartId, ci.ProductId })
//          .IsUnique()
//          .HasDatabaseName("UQ_CartItems_Cart_Product");

//entity.HasIndex(ci => ci.ProductId)
//          .HasDatabaseName("IX_CartItems_ProductId");

//entity.HasOne(ci => ci.Cart)
//          .WithMany(c => c.CartItems)
//          .HasForeignKey(ci => ci.CartId)
//          .OnDelete(DeleteBehavior.Restrict);

//entity.HasOne(ci => ci.Product)
//          .WithMany()
//          .HasForeignKey(ci => ci.ProductId)
//          .OnDelete(DeleteBehavior.Restrict);
//});
//}
//    }
////}
///



using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }

    public DbSet<Category> Categories { get; set; }

    public DbSet<User> Users { get; set; }

    public DbSet<Wishlist> Wishlists { get; set; }

    public DbSet<Cart> Carts { get; set; }

    public DbSet<CartItem> CartItems { get; set; }

    public DbSet<Order> Orders { get; set; }

    public DbSet<OrderItem> OrderItems { get; set; }

    public DbSet<Payment> Payments { get; set; }

    public DbSet<Inventory> Inventories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Category configuration
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.CategoryId);

            entity.Property(c => c.CategoryName)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.HasIndex(c => c.CategoryName)
                  .IsUnique();

            entity.Property(c => c.Description)
                  .HasMaxLength(500);

            entity.Property(c => c.IsActive)
                  .HasDefaultValue(true);
        });

        // Product configuration
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.ProductId);

            entity.Property(p => p.ProductName)
                  .IsRequired()
                  .HasMaxLength(150);

            entity.Property(p => p.ImageUrl)
                  .HasMaxLength(500)
                  .IsRequired(false);

            entity.Property(p => p.Description)
                  .HasMaxLength(500);

            entity.Property(p => p.Price)
                  .HasPrecision(18, 2);

            entity.Property(p => p.IsActive)
                  .HasDefaultValue(true);

            // One Category -> Many Products
            entity.HasOne(p => p.Category)
                  .WithMany(c => c.Products)
                  .HasForeignKey(p => p.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");

            entity.HasKey(u => u.UserId);

            entity.Property(u => u.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(u => u.Email)
                  .IsRequired()
                  .HasMaxLength(256);

            entity.HasIndex(u => u.Email)
                  .IsUnique()
                  .HasDatabaseName("UQ_Users_Email");

            entity.Property(u => u.PasswordHash)
                  .IsRequired()
                  .HasMaxLength(500);

            entity.Property(u => u.Role)
                  .IsRequired()
                  .HasMaxLength(20);

            entity.Property(u => u.IsActive)
                  .HasDefaultValue(true);
        });

        // Wishlist configuration
        modelBuilder.Entity<Wishlist>(entity =>
        {
            entity.ToTable("Wishlists");

            entity.HasKey(w => w.WishlistId);

            entity.Property(w => w.AddedAt)
                  .HasDefaultValueSql("GETDATE()");

            entity.HasIndex(w => new { w.UserId, w.ProductId })
                  .IsUnique()
                  .HasDatabaseName("UQ_Wishlists_User_Product");

            // One User -> Many Wishlist Items
            entity.HasOne(w => w.User)
                  .WithMany()
                  .HasForeignKey(w => w.UserId)
                  .OnDelete(DeleteBehavior.Restrict);

            // One Product -> Many Wishlist Items
            entity.HasOne(w => w.Product)
                  .WithMany()
                  .HasForeignKey(w => w.ProductId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Cart configuration
        modelBuilder.Entity<Cart>(entity =>
        {
            entity.ToTable("Carts");

            entity.HasKey(c => c.CartId);

            entity.HasIndex(c => c.UserId)
                  .IsUnique()
                  .HasDatabaseName("UQ_Carts_UserId");

            // One User -> One Cart
            entity.HasOne(c => c.User)
                  .WithOne()
                  .HasForeignKey<Cart>(c => c.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // CartItem configuration
        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.ToTable("CartItems");

            entity.HasKey(ci => ci.CartItemId);

            entity.HasIndex(ci => new { ci.CartId, ci.ProductId })
                  .IsUnique()
                  .HasDatabaseName("UQ_CartItems_Cart_Product");

            entity.HasIndex(ci => ci.ProductId)
                  .HasDatabaseName("IX_CartItems_ProductId");

            // One Cart -> Many Cart Items
            entity.HasOne(ci => ci.Cart)
                  .WithMany(c => c.CartItems)
                  .HasForeignKey(ci => ci.CartId)
                  .OnDelete(DeleteBehavior.Restrict);

            // One Product -> Many Cart Items
            entity.HasOne(ci => ci.Product)
                  .WithMany()
                  .HasForeignKey(ci => ci.ProductId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Order configuration
        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Orders");

            entity.HasKey(o => o.OrderId);

            entity.Property(o => o.TotalAmount)
                  .HasPrecision(18, 2);

            entity.Property(o => o.OrderStatus)
                  .IsRequired()
                  .HasMaxLength(30)
                  .HasDefaultValue("Pending");

            entity.Property(o => o.DeliveryAddress)
                  .IsRequired()
                  .HasMaxLength(500);

            entity.HasIndex(o => o.UserId);

            // One User -> Many Orders
            entity.HasOne(o => o.User)
                  .WithMany()
                  .HasForeignKey(o => o.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // OrderItem configuration
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("OrderItems");

            entity.HasKey(oi => oi.OrderItemId);

            entity.Property(oi => oi.UnitPrice)
                  .HasPrecision(18, 2);

            entity.ToTable("OrderItems", table =>
            {
                table.HasCheckConstraint(
                    "CK_OrderItems_Quantity",
                    "[Quantity] > 0");
            });

            entity.HasIndex(oi => oi.ProductId);

            // One Order -> Many OrderItems
            entity.HasOne(oi => oi.Order)
                  .WithMany(o => o.OrderItems)
                  .HasForeignKey(oi => oi.OrderId)
                  .OnDelete(DeleteBehavior.Restrict);

            // One Product -> Many OrderItems
            entity.HasOne(oi => oi.Product)
                  .WithMany()
                  .HasForeignKey(oi => oi.ProductId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Payment configuration
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.ToTable("Payments");

            entity.HasKey(p => p.PaymentId);

            entity.Property(p => p.Amount)
                  .HasPrecision(18, 2);

            entity.Property(p => p.PaymentMethod)
                  .IsRequired()
                  .HasMaxLength(50);

            entity.Property(p => p.PaymentStatus)
                  .IsRequired()
                  .HasMaxLength(30)
                  .HasDefaultValue("Pending");

            // One Order -> One Payment
            entity.HasIndex(p => p.OrderId)
                  .IsUnique();

            entity.HasOne(p => p.Order)
                  .WithOne(o => o.Payment)
                  .HasForeignKey<Payment>(p => p.OrderId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Inventory configuration
        modelBuilder.Entity<Inventory>(entity =>
        {
            //entity.ToTable("Inventories");

            entity.ToTable("Inventories", table =>
            {
                table.HasCheckConstraint(
                    "CK_Inventories_AvailableStock",
                    "[AvailableStock] >= 0");

                table.HasCheckConstraint(
                    "CK_Inventories_ReorderLevel",
                    "[ReorderLevel] >= 0");
            });

            entity.HasKey(i => i.InventoryId);

            entity.HasIndex(i => i.ProductId)
                  .IsUnique();

            entity.Property(i => i.AvailableStock)
                  .IsRequired();

            entity.Property(i => i.ReorderLevel)
                  .HasDefaultValue(5);

            entity.Property(i => i.LastUpdated)
                  .IsRequired();

            // One Product -> One Inventory
            entity.HasOne(i => i.Product)
                  .WithOne(p => p.Inventory)
                  .HasForeignKey<Inventory>(i => i.ProductId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

    } 
}

