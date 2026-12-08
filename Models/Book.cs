
using System.ComponentModel.DataAnnotations.Schema;
namespace Book_Store_API.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Year { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? OldPrice { get; set; }
        public int Stock { get; set; }
        public double Rating { get; set; }
        public int ReviewsCount { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsBestSeller { get; set; }
        public bool IsRecommended { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}
