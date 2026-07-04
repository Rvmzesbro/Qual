using System.Net.Http.Headers;
using System.Net.Http.Json;
using Library.Shared.DTOs.Auth;
using Microsoft.JSInterop;

namespace Library.Client.Services;

public class AuthService
{
    public readonly HttpClient http;
    public readonly IJSRuntime js;

    public AuthService(HttpClient httpClient, IJSRuntime js)
    {
        http = httpClient;
        this.js = js;
    }


    public async Task SaveToken(AuthResponse auth)
    {
        await js.InvokeVoidAsync("localStorage.setItem", "token", auth.Token);
        await js.InvokeVoidAsync("localStorage.setItem", "role",  auth.Role);
        
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);
    }

    public async Task Logout()
    {
        await js.InvokeVoidAsync("localStorage.removeItem", "token");
        await js.InvokeVoidAsync("localStorage.removeItem", "role");
        http.DefaultRequestHeaders.Authorization = null;
    }

    public async Task<bool> IsAuth()
    {
        var token = await js.InvokeAsync<string>("localStorage.getItem",  "token");
        
        return !string.IsNullOrEmpty(token);
    }

    public async Task<string?> GetRole()
    {
        return await js.InvokeAsync<string>("localStorage.getItem", "role");
    }

    public async Task<string?> Login(LoginRequest request)
    {
        var response = await http.PostAsJsonAsync("api/auth/login", request);

        if (!response.IsSuccessStatusCode)
        {
            return "Ошибка авторизации";
        }

        var result = await response.Content.ReadFromJsonAsync<AuthResponse>();

        if (result is null)
        {
            return "Ошибка авторизации";
        }

        await SaveToken(result);

        return null;
    }

    public async Task<string?> Register(RegisterRequest request)
    {
        var response = await http.PostAsJsonAsync("api/auth/register", request);

        if (!response.IsSuccessStatusCode)
        {
            return "Ошибка регистрации";
        }
        
        var result = await response.Content.ReadFromJsonAsync<AuthResponse>();

        if (result is null)
        {
            return "Ошибка регистрации";
        }
        
        await SaveToken(result);
        
        return null;
    }
}