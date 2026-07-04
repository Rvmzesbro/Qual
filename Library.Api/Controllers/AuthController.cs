using Library.Api.Interfaces;
using Library.Shared.DTOs.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    public readonly IAuthService service;
    
    public AuthController(IAuthService service)
    {
        this.service = service;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse?>> Login(LoginRequest request)
    {
        var result = await service.Login(request);

        if (result is null)
        {
            return Unauthorized();
        }
        
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse?>> Register(RegisterRequest request)
    {
        var result = await service.Register(request);

        if (result is null)
        {
            return BadRequest();
        }
        
        return Ok(result);
    }
}