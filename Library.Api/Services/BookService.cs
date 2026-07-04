using Library.Api.Data;
using Library.Api.Data.Entities;
using Library.Api.Interfaces;
using Library.Shared.DTOs.Books;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Services;

public class BookService : IBookService
{
    public readonly AppDbContext db;
    
    public BookService(AppDbContext db)
    {
        this.db = db;
    }

    public async Task<List<BookDto>> GetAll()
    {
        return await db.Books.AsNoTracking().Take(100).Select(p => new BookDto()
        {
            Id = p.Id,
            Name = p.Name,
            Status = p.Status,
            ReleaseDate = p.ReleaseDate,
            Type = p.Type,
        }).ToListAsync();
    }

    public async Task<BookDto?> GetById(int id)
    {
        return await db.Books.Where(p => p.Id == id).Select(p => new BookDto()
        {
            Id = p.Id,
            Name = p.Name,
            Status = p.Status,
            ReleaseDate = p.ReleaseDate,
            Type = p.Type,
        }).FirstOrDefaultAsync();
    }

    public async Task<BookDto> CreateBook(CreateBookRequest request)
    {
        var book = new Book()
        {
            Name = request.Name,
            ReleaseDate = request.ReleaseDate.ToUniversalTime(),
            Status = request.Status,
            Type = request.Type,
        };

        await db.Books.AddAsync(book);
        await db.SaveChangesAsync();
        return new BookDto()
        {
            Id = book.Id,
            Name = book.Name,
            Status = book.Status,
            ReleaseDate = book.ReleaseDate,
            Type = book.Type,
        };
    }

    public async Task<bool> UpdateBook(UpdateBookRequest request, int id)
    {
        var book = await db.Books.FirstOrDefaultAsync(p => p.Id == id);

        if (book is null)
        {
            return false;
        }
        
        book.Name = request.Name;
        book.ReleaseDate = request.ReleaseDate;
        book.Status = request.Status;
        book.Type = request.Type;
        
        await db.SaveChangesAsync();
        return true;

    }
    
    public async Task<bool> DeleteBook(int id)
    {
        var book = await db.Books.FirstOrDefaultAsync(p => p.Id == id);

        if (book is null)
        {
            return false;
        }
        
        db.Books.Remove(book);
        
        await db.SaveChangesAsync();
        return true;

    }
}