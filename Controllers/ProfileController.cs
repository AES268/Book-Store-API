using System.Security.Claims;
using Book_Store_API.Dtos;
using Book_Store_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace Book_Store_API.Controllers
{
    //public class ProfileController
    //{
    //}
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var user = await _userManager.FindByIdAsync(UserId);
            if (user == null) return NotFound();

            return Ok(new { user.FName, user.LName, user.Email, user.PhoneNumber, user.Address });
        }

        // PUT api/profile
        [HttpPut]
        public async Task<IActionResult> Update(ProfileDto dto)
        {
            var user = await _userManager.FindByIdAsync(UserId);
            if (user == null) return NotFound();

            user.FName = dto.FirstName;
            user.LName = dto.LastName;
            user.Email = dto.Email;
            user.UserName = dto.Email;
            user.PhoneNumber = dto.PhoneNumber;
            user.Address = dto.Address;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded) return BadRequest(result.Errors);

            return Ok("Profile updated");
        }
    }
}
