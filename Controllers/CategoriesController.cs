using Book_Store_API.Data;
using Microsoft.AspNetCore.Mvc;
namespace Book_Store_API.Controllers
{
    //public class CategoriesController
    //{
    //}
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        // GET api/categories
        [HttpGet]
        public IActionResult GetAll()
        {
            var categories = _context.Categories
                .Select(c => new { c.Id, c.Name, BooksCount = c.Books.Count })
                .ToList();
            return Ok(categories);
        }
    }
}
