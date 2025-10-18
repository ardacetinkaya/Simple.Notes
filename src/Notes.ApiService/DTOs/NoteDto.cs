using System.ComponentModel.DataAnnotations;

namespace Notes.ApiService.DTOs;

public record NoteDto(Guid Id, string Content, string? Category, DateTimeOffset CreatedAt, DateTimeOffset? UpdatedAt);

public record SaveNoteDto
{
    [Required(ErrorMessage = "Content is required")]
    [StringLength(1000, ErrorMessage = "Content cannot exceed 1000 characters")]
    [MinLength(1, ErrorMessage = "Content cannot be empty")]
    public string Content { get; init; } = null!;
    
    [StringLength(50, ErrorMessage = "Category cannot exceed 50 characters")]
    public string? Category { get; init; }
}