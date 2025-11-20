namespace ECommerce.Users.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsEmailVerified { get; set; }

        public string? ProfilePictureUrl { get; set; }

        public List<string> Roles { get; set; } = new List<string>();
    }
}
