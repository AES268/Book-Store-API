using System.Security.Claims;
using Book_Store_API.Data;
using Book_Store_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Book_Store_API.Controllers
{
    //public class Wishlistcontroller
    //{
    //}
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WishlistController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WishlistController(AppDbContext context)
        {
            _context = context;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpGet]
        public IActionResult GetAll()
        {
            var items = _context.WishlistItems
                .Where(w => w.UserId == UserId)
                .Select(w => new { w.Id, w.BookId, w.Book.Title, w.Book.Author, w.Book.Price })
                .ToList();
            return Ok(items);
        }

        [HttpPost("{bookId}")]
        public IActionResult Add(int bookId)
        {
            if (!_context.Books.Any(b => b.Id == bookId)) return NotFound("Book not found");

            if (!_context.WishlistItems.Any(w => w.UserId == UserId && w.BookId == bookId))
            {
                _context.WishlistItems.Add(new WishlistItem { UserId = UserId, BookId = bookId });
                _context.SaveChanges();
            }
            return Ok("Added to wishlist");
        }

        [HttpDelete("{id}")]
        public IActionResult Remove(int id)
        {
            var item = _context.WishlistItems.FirstOrDefault(w => w.Id == id && w.UserId == UserId);
            if (item == null) return NotFound();

            _context.WishlistItems.Remove(item);
            _context.SaveChanges();
            return Ok("Removed from wishlist");
        }
    }
}
