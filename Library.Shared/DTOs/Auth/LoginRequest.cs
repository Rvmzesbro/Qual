using System.ComponentModel.DataAnnotations;

namespace Library.Shared.DTOs.Auth;

public class LoginRequest
{
    [Required]
    public string Username { get; set; }
    [Required]
    public string Password { get; set; }
}