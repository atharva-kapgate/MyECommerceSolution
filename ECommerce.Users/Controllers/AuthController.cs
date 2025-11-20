using ECommerce.Users.DTOs;
using ECommerce.Users.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Users.Controllers
{
    [ApiController]
    //[Route("auth")]
    [Route("users/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("signup")]
        [AllowAnonymous]
        public async Task<IActionResult> Signup(UserRegisterDto dto)
        {
            var user = await _userService.Signup(dto);

            return Ok(new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                IsEmailVerified = user.IsEmailVerified,
                Roles = new List<string> { dto.Role }
            });
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(UserLoginDto dto)
        {
            var token = await _userService.Login(dto);

            if (token == "Invalid email or password" || token == "Email not verified")
                return Unauthorized(token);

            return Ok(new { Token = token });
        }

        [HttpPost("verify-email")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyEmail(EmailVerifyDto dto)
        {
            var result = await _userService.VerifyEmail(dto.Email, dto.Otp);
            if (!result) return BadRequest("Invalid or expired OTP");
            return Ok("Email verified successfully");
        }

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            var result = await _userService.SendPasswordResetOtp(dto.Email);
            if (!result) return BadRequest("Email not found");
            return Ok("Password reset OTP sent to your email");
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            var result = await _userService.ResetPassword(dto.Email, dto.Otp, dto.NewPassword);
            if (!result) return BadRequest("Invalid or expired OTP");
            return Ok("Password reset successfully");
        }


        [HttpPost("resend-verification-otp")]

        [AllowAnonymous]
        public async Task<IActionResult> ResendVerificationOtp([FromBody] EmailVerifyDto dto)
        {
            var result = await _userService.ResendVerificationOtp(dto.Email);
            if (!result) return BadRequest("Cannot resend OTP. User may already be verified or email not found.");

            return Ok("New OTP sent to your email.");
        }

    }
}
