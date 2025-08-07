using Microsoft.EntityFrameworkCore;
using Project_ITI.Models;

namespace Project_ITI.Context
{
    public class CompanyContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=DESKTOP-O86GMNI;Database=MVC_ProductsApp;Trusted_Connection=True;TrustServerCertificate=True";
            optionsBuilder.UseSqlServer(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed Data if needed
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "Electronics", Description = "Phones & Laptops" },
                new Category { CategoryId = 2, Name = "Clothing", Description = "Men & Women Wear" }
            );

            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, FirstName = "Ali", LastName = "Sami", Email = "ali@test.com", Password = "pass1234" }
            );

            base.OnModelCreating(modelBuilder);
        }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<Product> Products { get; set; }  
    }
}
