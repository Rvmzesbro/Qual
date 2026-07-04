using System.ComponentModel.DataAnnotations;
using Library.Shared.Enums;

namespace Library.Shared.DTOs.Books;

public class UpdateBookRequest
{
    [Required]
    [MinLength(3)]
    [MaxLength(100)]
    public string Name { get; set; }
    [Required]
    public StatusBook Status { get; set; }
    [Required]
    public TypeBook Type { get; set; }
    [Required]
    public DateTime ReleaseDate { get; set; }
}