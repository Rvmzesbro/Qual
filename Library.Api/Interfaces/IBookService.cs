using Library.Shared.DTOs.Books;

namespace Library.Api.Interfaces;

public interface IBookService
{
    Task<List<BookDto>> GetAll();
    Task<BookDto?> GetById(int id);
    Task<BookDto> CreateBook(CreateBookRequest request);
    Task<bool> UpdateBook(UpdateBookRequest request, int id);
    Task<bool> DeleteBook(int id);
}