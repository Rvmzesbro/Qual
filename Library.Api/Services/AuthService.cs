using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Library.Api.Data;
using Library.Api.Data.Entities;
using Library.Api.Interfaces;
using Library.Shared.DTOs.Auth;
using Library.Shared.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Library.Api.Services;

public class AuthService : IAuthService
{
    public readonly AppDbContext db;
    public readonly IConfiguration config;
    public readonly IPasswordHasher<User> hasher;

    public AuthService(AppDbContext db, IConfiguration configuration, IPasswordHasher<User> hasher)
    {
        this.db = db;
        config = configuration;
        this.hasher = hasher;
    }

    public AuthResponse CreateResponse(User user)
    {
        var jwtKey = config["Jwt:Key"] ?? throw new Exception("Нету");
        var jwtIssuer = config["Jwt:Issuer"] ?? throw new Exception("Нету");
        var jwtAudience = config["Jwt:Audience"] ?? throw new Exception("Нету");

        var claim = new List<Claim>
        {
            new (ClaimTypes.NameIdentifier, user.Id.ToString()),
            new (ClaimTypes.Name, user.Username),
            new (ClaimTypes.Role, user.Role.ToString()),
        };
        
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claim,
            signingCredentials:cred,
            expires:DateTime.Now.AddHours(2)
            );

        var tokenValue = new JwtSecurityTokenHandler().WriteToken(token);

        return new AuthResponse()
        {
            Token = tokenValue,
            Username = user.Username,
            UserId = user.Id,
            Role = user.Role,
        };
    }


    public async Task<AuthResponse?> Login(LoginRequest request)
    {
        var email = request.Username.Trim().ToLower();

        var user = await db.Users.FirstOrDefaultAsync(p => p.Username ==  email);

        if (user is null)
        {
            return null;
        }

        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return CreateResponse(user);
    }

    public async Task<AuthResponse?> Register(RegisterRequest request)
    {
        var email = request.Username.Trim().ToLower();
        
        var exist = await db.Users.AnyAsync(p => p.Username ==  email);

        if (exist)
        {
            return null;
        }

        var user = new User()
        {
            Username = email,
            Role = UserRole.User
        };

        user.PasswordHash = hasher.HashPassword(user, request.Password);

        await db.Users.AddAsync(user);
        await db.SaveChangesAsync();
        return CreateResponse(user);
    }
}