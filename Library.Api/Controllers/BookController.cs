using Library.Api.Interfaces;
using Library.Shared.DTOs.Books;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BookController : ControllerBase
{
    public readonly IBookService service;
    
    public BookController(IBookService service)
    {
        this.service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<BookDto>>> GetAll()
    {
        var result = await service.GetAll();
        
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDto?>> GetById(int id)
    {
        var result = await service.GetById(id);
        if (result is null)
        {
            return NotFound();
        }
        
        return Ok(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<BookDto>> CreateBook(CreateBookRequest request)
    {
        var book = await service.CreateBook(request);

        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }
    
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult> UpdateBook(UpdateBookRequest request, int id)
    {
        var book = await service.UpdateBook(request, id);

        if (!book)
        {
            return NotFound();
        }
        
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteBook(int id)
    {
        var book = await service.DeleteBook(id);

        if (!book)
        {
            return NotFound();
        }
        
        return NoContent();
    }
}