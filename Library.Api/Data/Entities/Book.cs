using Library.Shared.Enums;

namespace Library.Api.Data.Entities;

public class Book
{
    public int Id { get; set; }
    public string Name { get; set; }
    public StatusBook Status { get; set; }
    public TypeBook Type { get; set; }
    public DateTime ReleaseDate { get; set; }
}