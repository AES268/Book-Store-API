using Book_Store_API.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace Book_Store_API.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Book> Books { get; set; } = null!;
        public DbSet<CartItem> CartItems { get; set; } = null!;
        public DbSet<WishlistItem> WishlistItems { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Business" },
                new Category { Id = 2, Name = "Kids" },
                new Category { Id = 3, Name = "Art" },
                new Category { Id = 4, Name = "History" }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Rich Dad Poor Dad", Author = "Robert T. Kiyosaki", Description = "What the rich teach their kids about money.", Year = 1997, Price = 30, OldPrice = 45, Stock = 4, Rating = 4.2, ReviewsCount = 180, ImageUrl = "images/book1.png", IsBestSeller = true, IsRecommended = true, CategoryId = 1 },
                new Book { Id = 2, Title = "The Psychology of Money", Author = "Morgan Housel", Description = "Timeless lessons on wealth and happiness.", Year = 2020, Price = 25, Stock = 20, Rating = 4.6, ReviewsCount = 310, ImageUrl = "images/book2.png", IsBestSeller = true, CategoryId = 1 },
                new Book { Id = 3, Title = "Charlotte's Web", Author = "E. B. White", Description = "A pig, a spider and a friendship.", Year = 1952, Price = 12, OldPrice = 18, Stock = 15, Rating = 4.7, ReviewsCount = 95, ImageUrl = "images/book3.png", IsRecommended = true, CategoryId = 2 },
                new Book { Id = 4, Title = "The Little Prince", Author = "Antoine de Saint-Exupery", Description = "A pilot meets a boy from another planet.", Year = 1943, Price = 15, Stock = 30, Rating = 4.8, ReviewsCount = 420, ImageUrl = "images/book4.png", IsBestSeller = true, CategoryId = 2 },
                new Book { Id = 5, Title = "The Story of Art", Author = "E. H. Gombrich", Description = "The classic history of art for everyone.", Year = 1950, Price = 40, Stock = 8, Rating = 4.5, ReviewsCount = 60, ImageUrl = "images/book5.png", IsRecommended = true, CategoryId = 3 },
                new Book { Id = 6, Title = "Sapiens", Author = "Yuval Noah Harari", Description = "A brief history of humankind.", Year = 2011, Price = 35, OldPrice = 50, Stock = 12, Rating = 4.4, ReviewsCount = 520, ImageUrl = "images/book6.png", IsBestSeller = true, CategoryId = 4 }
            );
        }
    }
}
