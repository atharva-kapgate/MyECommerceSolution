using ECommerce.Users.Context;
using ECommerce.Users.DTOs;
using ECommerce.Users.Entities;
using ECommerce.Users.Services.Interfaces;
using ECommerce.Users.Utils;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ECommerce.Users.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly UsersDbContext _context;
        private readonly IEmailService _emailService;
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly string _jwtKey;


        //constructor declare kiya hai 
        public UserService(
     UsersDbContext context,
     IEmailService emailService,
     IOptions<ECommerce.Users.Utils.JwtSettings> jwtOptions)
        {
            _context = context;
            _emailService = emailService;
            _passwordHasher = new PasswordHasher<User>();
            _jwtKey = jwtOptions.Value.Key;  // fetch the key
        }

        // SIGNUP
        public async Task<User> Signup(UserRegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                throw new Exception("Email already exists");

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email
            };

            // Hash password
            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Assign Role
            var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name.ToLower() == dto.Role.ToLower());
            if (role == null)
            {
                role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "Customer"); // default
            }

            var userRole = new UserRole
            {
                UserId = user.Id,
                RoleId = role!.Id
            };
            _context.UserRoles.Add(userRole);
            await _context.SaveChangesAsync();

            // Generate OTP for Email Verification
            var otp = OtpGenerator.GenerateOtp();
            var verification = new VerificationCode
            {
                UserId = user.Id,
                Code = otp,
                Type = "EmailVerification",
                ExpiresAt = DateTime.UtcNow.AddMinutes(10)
            };

            _context.VerificationCodes.Add(verification);
            await _context.SaveChangesAsync();

            // Send Email OTP
            var subject = "Verify your email";
            var body = $"Hello {user.FullName},<br/>Your OTP for email verification is: <b>{otp}</b><br/>It expires in 10 minutes.";


            await _emailService.SendEmailAsync(user.Email, subject, body);

            return user;
        }

        // LOGIN
        public async Task<string> Login(UserLoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null) return "Invalid email or password";

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (result == PasswordVerificationResult.Failed)
                return "Invalid email or password";

            if (!user.IsEmailVerified)
                return "Email not verified";

            // Get roles
            var roles = await _context.UserRoles
                .Include(ur => ur.Role)
                .Where(ur => ur.UserId == user.Id)
                .Select(ur => ur.Role.Name)
                .ToListAsync();

            // Generate JWT
            var claims = new List<Claim>
            {
                new Claim("id", user.Id.ToString()),
                new Claim("email", user.Email)
            };

            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtKey);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        // VERIFY EMAIL OTP
        public async Task<bool> VerifyEmail(string email, string otp)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return false;

            var codeEntry = await _context.VerificationCodes
                .Where(vc => vc.UserId == user.Id && vc.Type == "EmailVerification" && !vc.IsUsed)
                .OrderByDescending(vc => vc.CreatedAt)
                .FirstOrDefaultAsync();

            if (codeEntry == null || codeEntry.ExpiresAt < DateTime.UtcNow || codeEntry.Code != otp)
                return false;

            user.IsEmailVerified = true;
            codeEntry.IsUsed = true;
            await _context.SaveChangesAsync();

            return true;
        }

        // SEND OTP FOR FORGOT PASSWORD
        public async Task<bool> SendPasswordResetOtp(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return false;

            var otp = OtpGenerator.GenerateOtp();
            var verification = new VerificationCode
            {
                UserId = user.Id,
                Code = otp,
                Type = "PasswordReset",
                ExpiresAt = DateTime.UtcNow.AddMinutes(10)
            };

            _context.VerificationCodes.Add(verification);
            await _context.SaveChangesAsync();

            var subject = "Password Reset OTP";
            var body = $"Hello {user.FullName},<br/>Your OTP for password reset is: <b>{otp}</b><br/>It expires in 10 minutes.";
            await _emailService.SendEmailAsync(user.Email, subject, body);

            return true;
        }

        // RESET PASSWORD USING OTP
        public async Task<bool> ResetPassword(string email, string otp, string newPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return false;

            var codeEntry = await _context.VerificationCodes
                .Where(vc => vc.UserId == user.Id && vc.Type == "PasswordReset" && !vc.IsUsed)
                .OrderByDescending(vc => vc.CreatedAt)
                .FirstOrDefaultAsync();

            if (codeEntry == null || codeEntry.ExpiresAt < DateTime.UtcNow || codeEntry.Code != otp)
                return false;

            user.PasswordHash = _passwordHasher.HashPassword(user, newPassword);
            codeEntry.IsUsed = true;
            await _context.SaveChangesAsync();

            return true;
        }

        // HELPER: CHECK USER ROLE
        public async Task<bool> IsUserInRole(int userId, string roleName)
        {
            return await _context.UserRoles
                .Include(ur => ur.Role)
                .AnyAsync(ur => ur.UserId == userId && ur.Role.Name == roleName);
        }


        // Get user by ID
        public async Task<User?> GetUser(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        // Update user profile
        public async Task<User?> UpdateUser(int id, UpdateUserDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return null;

            user.FullName = dto.FullName;
            await _context.SaveChangesAsync();
            return user;
        }

        // Get roles of a user
        public async Task<List<string>> GetUserRoles(int userId)
        {
            return await _context.UserRoles
                .Include(ur => ur.Role)
                .Where(ur => ur.UserId == userId)
                .Select(ur => ur.Role.Name)
                .ToListAsync();
        }



        // In UserService class
        public async Task<bool> ResendVerificationOtp(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null || user.IsEmailVerified) return false;

            var otp = OtpGenerator.GenerateOtp();
            var verification = new VerificationCode
            {
                UserId = user.Id,
                Code = otp,
                Type = "EmailVerification",
                ExpiresAt = DateTime.UtcNow.AddMinutes(10)
            };

            _context.VerificationCodes.Add(verification);
            await _context.SaveChangesAsync();

            var subject = "Verify your email - new OTP";
            var body = $"Hello {user.FullName},<br/>Your new OTP for email verification is: <b>{otp}</b><br/>It expires in 10 minutes.";
            await _emailService.SendEmailAsync(user.Email, subject, body);

            return true;
        }

    }
}
