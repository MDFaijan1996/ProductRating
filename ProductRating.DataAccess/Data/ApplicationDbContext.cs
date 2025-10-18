using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProductRating.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace ProductRating.DataAcess.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser, IdentityRole, string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<ApplicationRole> ApplicationRoles { get; set; }
        
        public DbSet<prd00size> prd00sizes { get; set; }
        
        public DbSet<prd01category> prd01categories { get; set; }

        public DbSet<prd02product> prd02products { get; set; }

        public DbSet<prd03product_size> prd03product_sizes { get; set; }

        public DbSet<prd04product_image> prd04product_images { get; set; }
        public DbSet<rat01rating_reviews> rat01rating_reviews { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("dbo");
            base.OnModelCreating(modelBuilder);

            // prd00size Configuration
            modelBuilder.Entity<prd00size>()
            .HasIndex(s => s.prd00size_name)
            .IsUnique()
            .HasDatabaseName("ix_prd00size_name");

            // prd01category Configuration
            modelBuilder.Entity<prd01category>()
                .HasIndex(c => c.prd01name)
                .IsUnique()
                .HasDatabaseName("ix_prd01category_name");

            // prd02product Configuration
            modelBuilder.Entity<prd02product>()
                .HasIndex(p => p.prd02name)
                .IsUnique()
                .HasDatabaseName("ix_prd02product_name");

            modelBuilder.Entity<prd02product>()
                .HasOne(p => p.prd01category)
                .WithMany(c => c.prd02products)
                .HasForeignKey(p => p.prd02prd01uin)
                .OnDelete(DeleteBehavior.Restrict);

            // prd03product_size Configuration
            modelBuilder.Entity<prd03product_size>()
                .HasKey(ps => ps.prd03uin);

            modelBuilder.Entity<prd03product_size>()
                .HasOne(ps => ps.prd02product)
                .WithMany(p => p.prd03product_sizes)
                .HasForeignKey(ps => ps.prd03prd02uin)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<prd03product_size>()
                .HasOne(ps => ps.prd00size)
                .WithMany(s => s.prd03product_sizes)
                .HasForeignKey(ps => ps.prd03prd00uin)
                .OnDelete(DeleteBehavior.Restrict);

            // prd04product_image Configuration
            modelBuilder.Entity<prd04product_image>()
                .HasOne(pi => pi.prd02product)
                .WithMany(p => p.prd04product_images)
                .HasForeignKey(pi => pi.prd04prd02uin)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
