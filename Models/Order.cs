using System.ComponentModel.DataAnnotations.Schema;
namespace Book_Store_API.Models
{
    public enum OrderStatus
    {
        InProgress,
        Completed,
        Canceled
    }

    public class Order
    {
        public int Id { get; set; } public string UserId { get; set; } = string.Empty; public DateTime OrderDate { get; set; } public OrderStatus Status { get; set; } public string Address {  get; set; } = string.Empty;
        public List<OrderItem> Items { get; set; } = new();
        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }
    }
}
