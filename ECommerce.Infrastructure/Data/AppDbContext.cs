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
    }
}

