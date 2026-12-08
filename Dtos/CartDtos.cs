using System.ComponentModel.DataAnnotations;
namespace Book_Store_API.Dtos
{
    //public class CartDtos
    //{
    //}

    public class AddToCartDto
    {
        public int BookId { get; set; }
        [Range(1, 100)] public int Quantity { get; set; } = 1;
    }

    public class UpdateQuantityDto
    {
        [Range(1, 100)] public int Quantity { get; set; }
    }

    public class CartItemDto
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total { get; set; }
    }

    public class CartDto
    {
        public List<CartItemDto> Items { get; set; } = new();
        public decimal Total { get; set; }
    }

    public class WishlistItemDto
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
