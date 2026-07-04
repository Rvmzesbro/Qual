using Library.Shared.Enums;

namespace Library.Shared.DTOs.Books;

public class BookDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public StatusBook Status { get; set; }
    public TypeBook Type { get; set; }
    public DateTime ReleaseDate { get; set; }
}