using Microsoft.AspNetCore.Identity;

namespace Book_Store_API.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FName { get; set; } = string.Empty; public string LName { get; set; } = string.Empty; public string Address { get; set; } = string.Empty;
    }
}
