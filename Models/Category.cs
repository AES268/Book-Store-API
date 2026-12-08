namespace Book_Store_API.Models
{
    public class Category
    {
        public int Id { get; set; } public string Name { get; set; } = string.Empty; public List<Book> Books { get; set; } = new();
    }
}
