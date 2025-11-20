namespace ECommerce.Users.Entities
{
    public class VerificationCode
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public string Code { get; set; } = string.Empty;    // OTP code
        public string Type { get; set; } = string.Empty;    // "EmailVerification" or "PasswordReset"
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
