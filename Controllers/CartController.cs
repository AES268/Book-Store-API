using System.Security.Claims;
using Book_Store_API.Data;
using Book_Store_API.Dtos;
using Book_Store_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Book_Store_API.Controllers
{
    //public class CartController
    //{
    //}
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpGet]
        public IActionResult GetCart()
        {
            var items = _context.CartItems
                .Where(c => c.UserId == UserId)
                .Select(c => new
                {
                    c.Id,
                    c.BookId,
                    c.Book.Title,
                    c.Book.Price,
                    c.Quantity,
                    Total = c.Book.Price * c.Quantity
                })
                .ToList();

            return Ok(new { items, total = items.Sum(i => i.Total) });
        }
        [HttpPost]
        public IActionResult Add(AddToCartDto dto)
        {
            if (!_context.Books.Any(b => b.Id == dto.BookId)) return NotFound("Book not found");

            var item = _context.CartItems.FirstOrDefault(c => c.UserId == UserId && c.BookId == dto.BookId);
            if (item == null)
                _context.CartItems.Add(new CartItem { UserId = UserId, BookId = dto.BookId, Quantity = dto.Quantity });
            else
                item.Quantity += dto.Quantity;

            _context.SaveChanges();
            return Ok("Added to cart");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateQuantity(int id, UpdateQuantityDto dto)
        {
            var item = _context.CartItems.FirstOrDefault(c => c.Id == id && c.UserId == UserId);
            if (item == null) return NotFound();

            item.Quantity = dto.Quantity;
            _context.SaveChanges();
            return Ok("Quantity updated");
        }

        [HttpDelete("{id}")]
        public IActionResult Remove(int id)
        {
            var item = _context.CartItems.FirstOrDefault(c => c.Id == id && c.UserId == UserId);
            if (item == null) return NotFound();

            _context.CartItems.Remove(item);
            _context.SaveChanges();
            return Ok("Removed from cart");
        }
    }
}
