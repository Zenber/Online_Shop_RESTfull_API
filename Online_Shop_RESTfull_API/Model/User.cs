namespace Online_Shop_RESTfull_API.Model
{
    public class User
    {
        public int UserId { get; set; }
        public string? UserName { get; set; } = string.Empty;
        public string? UserEmail { get; set; } = string.Empty;
        public string? PasswordHash { get; set; } = string.Empty;

        public string? Role { get; set; } = string.Empty;
    }
}
