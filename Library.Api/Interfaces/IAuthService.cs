using Library.Shared.DTOs.Auth;

namespace Library.Api.Interfaces;

public interface IAuthService
{
    Task<AuthResponse?> Login(LoginRequest request);
    Task<AuthResponse?> Register(RegisterRequest request);
}