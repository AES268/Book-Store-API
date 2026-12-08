using System.Security.Claims;
using Book_Store_API.Data;
using Book_Store_API.Dtos;
using Book_Store_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Book_Store_API.Controllers
{
    //public class OrdersController
    //{
    //}
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // POST api/orders   body: { "address": "Maadi, Cairo" }   (checkout)
        [HttpPost]
        public IActionResult Checkout(CheckoutDto dto)
        {
            var cartItems = _context.CartItems.Include(c => c.Book).Where(c => c.UserId == UserId).ToList();
            if (cartItems.Count == 0) return BadRequest("Your cart is empty");

            var order = new Order
            {
                UserId = UserId,
                OrderDate = DateTime.Now,
                Status = OrderStatus.InProgress,
                Address = dto.Address,
                Total = cartItems.Sum(c => c.Book.Price * c.Quantity),
                Items = cartItems.Select(c => new OrderItem
                {
                    BookId = c.BookId,
                    Quantity = c.Quantity,
                    UnitPrice = c.Book.Price
                }).ToList()
            };

            _context.Orders.Add(order);
            _context.CartItems.RemoveRange(cartItems);   // empty the cart
            _context.SaveChanges();
            return Ok(new { orderId = order.Id });
        }

        // GET api/orders   or   api/orders?status=Completed
        [HttpGet]
        public IActionResult GetMyOrders(OrderStatus? status)
        {
            var orders = _context.Orders.Where(o => o.UserId == UserId);

            if (status != null)
                orders = orders.Where(o => o.Status == status);

            var result = orders
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.Id,
                    o.OrderDate,
                    Status = o.Status.ToString(),
                    o.Address,
                    o.Total,
                    Items = o.Items.Select(i => new { i.BookId, i.Book.Title, i.Quantity, i.UnitPrice })
                })
                .ToList();

            return Ok(result);
        }
    }
}
