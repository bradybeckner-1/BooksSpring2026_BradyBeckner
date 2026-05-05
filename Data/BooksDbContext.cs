using BooksSpr2026_sec02.Models;
using BooksSpring2026.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BooksSpring2026.Data
{
    public class BooksDbContext : IdentityDbContext
    {
        public BooksDbContext(DbContextOptions<BooksDbContext> options) : base(options)
        {

        }

        public DbSet<Category> Categories {get; set;}

        public DbSet<Book> Books {get; set;}

        public DbSet<ApplicationUser> ApplicationUsers {get; set;}

        public DbSet<CartItem> CartItems { get; set;}

        public DbSet<Order> Orders {get; set;}

        public DbSet<OrderDetail> OrderDetails {get; set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                
                new Category {CategoryID = 1, Name = "Travel", Description = "This is the description for the Travel category."},

                new Category {CategoryID = 2, Name = "Fiction", Description = "This is the description for the Fiction category."},

                new Category {CategoryID = 3, Name = "Technology", Description = "This is the description for the Technology category."}



                );

            modelBuilder.Entity<Book>().HasData(
                new Book 
                { 
                    BookID = 1,
                    BookTitle = "Project Hail Mary",
                    Author = "Andy Weir",
                    Description = "Awesome space adventure!",
                    Price = 35.00m,
                    CategoryID = 2,
                    ImgUrl = ""
                },

                new Book
                {
                    BookID = 2,
                    BookTitle = "Traveling to outerspace",
                    Author = "Reed Richards",
                    Description = "How to travel through space at near light speed",
                    Price = 10.99m,
                    CategoryID = 1,
                    ImgUrl = ""
                },

                new Book
                {
                    BookID = 3,
                    BookTitle = "Stealth Suit Design",
                    Author = "Terry McGinnis",
                    Description = "How to create stealth suits to get past any advanced sensors",
                    Price = 25.00m,
                    CategoryID = 3,
                    ImgUrl = ""
                }

                );

            


        }

    }
}
