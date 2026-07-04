using Library.Shared.Enums;

namespace Library.Shared.DTOs.Auth;

public class AuthResponse
{
    public string Token { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; }
    public UserRole Role { get; set; }
}