using System.Net.Http.Headers;
using System.Net.Http.Json;
using Library.Shared.DTOs.Books;
using Microsoft.JSInterop;

namespace Library.Client.Services;

public class BookService
{
    public readonly HttpClient http;
    public readonly IJSRuntime js;
    
    public BookService(IJSRuntime js, HttpClient http)
    {
        this.js = js;
        this.http = http;
    }

    public async Task AddToken()
    {
        var token = await js.InvokeAsync<string>("localStorage.getItem", "token");

        if (!string.IsNullOrEmpty(token))
        {
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    public async Task<List<BookDto>> GetAll()
    {
        await AddToken();
        return await http.GetFromJsonAsync<List<BookDto>>("api/book") ?? new List<BookDto>();
    }

    public async Task<bool> CreateBook(CreateBookRequest request)
    {
        await AddToken();
        var result = await http.PostAsJsonAsync("api/book", request);
        return result.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateBook(UpdateBookRequest request, int id)
    {
        await AddToken();
        var result = await http.PutAsJsonAsync($"api/book/{id}", request);
        return result.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteBook(int id)
    {
        await AddToken();
        var result = await http.DeleteAsync($"api/book/{id}");
        return result.IsSuccessStatusCode;
    }
}