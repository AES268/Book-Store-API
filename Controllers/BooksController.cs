using Book_Store_API.Data;
using Microsoft.AspNetCore.Mvc;
namespace Book_Store_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BooksController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult GetAll(string? search, int? categoryId)
        {
            var books = _context.Books.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                books = books.Where(b => b.Title.Contains(search) || b.Author.Contains(search));

            if (categoryId != null)
                books = books.Where(b => b.CategoryId == categoryId);

            var result = books.Select(b => new
            {
                b.Id,
                b.Title,
                b.Author,
                b.Price,
                b.OldPrice,
                b.Rating,
                b.ImageUrl,
                Category = b.Category.Name
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var book = _context.Books
                .Where(b => b.Id == id)
                .Select(b => new
                {
                    b.Id,
                    b.Title,
                    b.Author,
                    b.Description,
                    b.Year,
                    b.Price,
                    b.OldPrice,
                    b.Stock,
                    b.Rating,
                    b.ReviewsCount,
                    b.ImageUrl,
                    Category = b.Category.Name
                })
                .FirstOrDefault();

            if (book == null) return NotFound();
            return Ok(book);
        }
    }
}
