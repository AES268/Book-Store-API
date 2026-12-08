using System.ComponentModel.DataAnnotations;
namespace Book_Store_API.Dtos
{
    public class OrderDtos
    {
    }

    public class CheckoutDto
    {
        [Required] public string Address { get; set; } = string.Empty;
    }

    public class OrderItemDto
    {
        public int BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class OrderDto
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
    }
}
