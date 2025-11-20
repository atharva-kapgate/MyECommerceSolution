using ECommerce.Users.Context;
using ECommerce.Users.DTOs;
using ECommerce.Users.Entities;
using ECommerce.Users.Services.Implementations;
using ECommerce.Users.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Users.Controllers
{
    [ApiController]
    [Route("users")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly CloudinaryService _cloudinaryService;
        private readonly UsersDbContext _context;

        // Default profile picture URL (can be hosted anywhere or in Cloudinary)
        private const string DefaultProfilePicUrl = "data:image/jpeg;base64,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";

        public UserController(IUserService userService, CloudinaryService cloudinaryService, UsersDbContext context)
        {
            _userService = userService;
            _cloudinaryService = cloudinaryService;
            _context = context;
        }

        // Get user profile
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _userService.GetUser(id);
            if (user == null) return NotFound();

            var roles = await _userService.GetUserRoles(id);

            return Ok(new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                IsEmailVerified = user.IsEmailVerified,
                Roles = roles,
                ProfilePictureUrl = string.IsNullOrEmpty(user.ProfilePictureUrl) ? DefaultProfilePicUrl : user.ProfilePictureUrl
            });
        }

        // Update user profile
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UpdateUserDto dto)
        {
            var updatedUser = await _userService.UpdateUser(id, dto);
            if (updatedUser == null) return NotFound();

            var roles = await _userService.GetUserRoles(id);

            return Ok(new UserDto
            {
                Id = updatedUser.Id,
                FullName = updatedUser.FullName,
                Email = updatedUser.Email,
                IsEmailVerified = updatedUser.IsEmailVerified,
                Roles = roles,
                ProfilePictureUrl = string.IsNullOrEmpty(updatedUser.ProfilePictureUrl) ? DefaultProfilePicUrl : updatedUser.ProfilePictureUrl
            });
        }

        // Upload profile picture
        [HttpPost("{id}/profile-picture")]
        public async Task<IActionResult> UploadProfilePicture(int id, IFormFile file)
        {
            var user = await _userService.GetUser(id);
            if (user == null) return NotFound();

            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded");

            var url = await _cloudinaryService.UploadProfilePicture(file, id.ToString());

            user.ProfilePictureUrl = url; // save the uploaded picture URL
            await _context.SaveChangesAsync();

            return Ok(new { ProfilePictureUrl = url });
        }
    }
}
