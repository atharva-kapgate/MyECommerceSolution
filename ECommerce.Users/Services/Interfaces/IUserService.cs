using ECommerce.Users.DTOs;
using ECommerce.Users.Entities;

namespace ECommerce.Users.Services.Interfaces
{
    public interface IUserService
    {
        // Auth related
        Task<User> Signup(UserRegisterDto dto);
        Task<string> Login(UserLoginDto dto);
        Task<bool> VerifyEmail(string email, string otp);
        Task<bool> SendPasswordResetOtp(string email);
        Task<bool> ResetPassword(string email, string otp, string newPassword);

        // Profile related
        Task<User?> GetUser(int id);
        Task<User?> UpdateUser(int id, UpdateUserDto dto);
        Task<List<string>> GetUserRoles(int userId);

        Task<bool> ResendVerificationOtp(string email);

    }
}
