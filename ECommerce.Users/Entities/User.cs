namespace ECommerce.Users.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public bool IsEmailVerified { get; set; } = false;  // NEW

        public string? ProfilePictureUrl { get; set; }



        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public ICollection<VerificationCode> VerificationCodes { get; set; } = new List<VerificationCode>();
    }
}
