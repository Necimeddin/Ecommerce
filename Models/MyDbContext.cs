using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Yeni_Porto_Demo.Models
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<Banner> Banners { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<Menu> Menus { get; set; }
        public DbSet<Review> Reviews { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Slider>().HasData(
            new Slider { Id = 1, Image = "slide-1.png", DisCount = "70% off", Price = 199, TrendWord = "Summer Sale" },
            new Slider { Id = 2, Image = "slide-2.jpg", DisCount = "40% off", Price = 300, TrendWord = "Great Deals" },
            new Slider { Id = 3, Image = "slide-3.jpg", DisCount = "30% off", Price = 250, TrendWord = "New Arrivals" }
            );

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Electronics" },
            new Category { Id = 2, Name = "Accessories" }
            );

            modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Battery Charger", CategoryId = 1, Price = 49, Image = "product-2.jpg", IsFeatured = true },
            new Product { Id = 2, Name = "Computer Mouse", CategoryId = 1, Price = 25, Image = "product-7.jpg", IsTopRated = true, Rating = 4.8 },
            new Product { Id = 3, Name = "Bluetooth Speaker", CategoryId = 2, Price = 99, Image = "product-9.jpg", IsBestSelling = true },
            new Product { Id = 4, Name = "Casual Note Bag", CategoryId = 2, Price = 59, Image = "product-11.jpg", Rating = 4.2 }
            );

            modelBuilder.Entity<ProductImage>().HasData(
            new ProductImage { Id = 1, ImageUrl = "/assets/images/products/product-11.jpg", ProductId = 1 },
            new ProductImage { Id = 2, ImageUrl = "/assets/images/products/product-11-2.jpg", ProductId = 1 },
            new ProductImage { Id = 3, ImageUrl = "/assets/images/products/product-12.jpg", ProductId = 1 },
            new ProductImage { Id = 4, ImageUrl = "/assets/images/products/product-12-2.jpg", ProductId = 1 }
            );

            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId });

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId);

            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Admin" },
                new Role { Id = 2, Name = "HR" },
                new Role { Id = 3, Name = "Menecer" },
                new Role { Id = 4, Name = "User" }
            );

            modelBuilder.Entity<RolePermission>()
           .HasKey(rp => new { rp.RoleId, rp.PermissionId });

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(rp => rp.RoleId);

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(rp => rp.PermissionId);

            modelBuilder.Entity<Permission>().HasData(
            new Permission { Id = 1, Name = "All Slider", Key = "Slider.Index" },
            new Permission { Id = 2, Name = "Add Slider", Key = "Slider.Create" },
            new Permission { Id = 3, Name = "Edit Slider", Key = "Slider.Edit" },
            new Permission { Id = 4, Name = "Delete Slider", Key = "Slider.Delete" },
            new Permission { Id = 5, Name = "All Product", Key = "Product.Index" },
            new Permission { Id = 6, Name = "Add Product", Key = "Product.Create" },
            new Permission { Id = 7, Name = "Edit Product", Key = "Product.Edit" },
            new Permission { Id = 8, Name = "Delete Product", Key = "Product.Delete" }
            );

            modelBuilder.Entity<Menu>()
                .HasMany(m => m.Children)
                .WithOne(m => m.Parent)
                .HasForeignKey(m => m.ParentId);

            modelBuilder.Entity<Menu>().HasData(
                new Menu { Id = 1, Title = "Slider", Icon = "fas fa-fw fa-images" },
                new Menu { Id = 2, Title = "Product", Icon = "fas fa-fw fa-box" },
                new Menu { Id = 3, Title = "Role", Url = "/Admin/UserRole/Index", Icon = "fas fa-fw fa-users" },
                new Menu { Id = 4, Title = "Role Permission", Url = "/Admin/RolePermission/Index", Icon = "fas fa-fw fa-user-shield" }
            );

            // Alt menyular (Slider)
            modelBuilder.Entity<Menu>().HasData(
                new Menu { Id = 5, Title = "All Sliders", Url = "/Admin/Slider/Index", ParentId = 1, PermissionKey = "Slider.View" },
                new Menu { Id = 6, Title = "Add Slide", Url = "/Admin/Slider/Create", ParentId = 1, PermissionKey = "Slider.Create" },
                new Menu { Id = 7, Title = "Edit Slide", Url = "/Admin/Slider/Edit", ParentId = 1, PermissionKey = "Slider.Edit" },
                new Menu { Id = 8, Title = "Delete Slide", Url = "/Admin/Slider/Delete", ParentId = 1, PermissionKey = "Slider.Delete" }
            );

            // Alt menyular (Product)
            modelBuilder.Entity<Menu>().HasData(
                new Menu { Id = 9, Title = "All Products", Url = "/Admin/Product/Index", ParentId = 2, PermissionKey = "Product.View" },
                new Menu { Id = 10, Title = "Add Product", Url = "/Admin/Product/Create", ParentId = 2, PermissionKey = "Product.Create" },
                new Menu { Id = 11, Title = "Edit Product", Url = "/Admin/Product/Edit", ParentId = 2, PermissionKey = "Product.Edit" },
                new Menu { Id = 12, Title = "Delete Product", Url = "/Admin/Product/Delete", ParentId = 2, PermissionKey = "Product.Delete" }
            );

            // CATEGORY PERMISSIONLAR
            modelBuilder.Entity<Permission>().HasData(
                new Permission { Id = 15, Name = "All Category", Key = "Category.Index" },
                new Permission { Id = 16, Name = "Add Category", Key = "Category.Create" },
                new Permission { Id = 17, Name = "Edit Category", Key = "Category.Edit" },
                new Permission { Id = 18, Name = "Delete Category", Key = "Category.Delete" }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu
                {
                    Id = 16,
                    Title = "Category",
                    Url = "/Admin/Category/Index",
                    Icon = "fas fa-fw fa-tags",
                    PermissionKey = "Category.Index",
                    ParentId = null
                }
            );
        }
    }
}