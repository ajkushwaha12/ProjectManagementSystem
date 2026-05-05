
using Microsoft.EntityFrameworkCore;
using ProductMangamentSystem.Models;
using System.Collections.Generic;

namespace Student_Management_System.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<SubCategory> SubCategories { get; set; }
        public DbSet<CategorySubCategory> CategorySubCategories { get; set; }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductSubCategory> ProductSubCategories { get; set; }
        public DbSet<ProductDescription> ProductDescriptions { get; set; }
        public DbSet<ProductPdf> ProductPdfs { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CategorySubCategory>()
                .HasKey(x => new { x.CategoryId, x.SubCategoryId });

            modelBuilder.Entity<ProductSubCategory>()
                .HasKey(x => new { x.ProductId, x.SubCategoryId });
        }
    }
}
