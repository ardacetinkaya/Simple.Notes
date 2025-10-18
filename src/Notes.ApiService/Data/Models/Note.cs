using System.ComponentModel.DataAnnotations;

namespace Notes.ApiService.Data.Models;

public class Note
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    [MaxLength(1000)]
    public string Content { get; set; } = string.Empty;
    
    [MaxLength(50)]
    public string? Category { get; set; }
    
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    
    public DateTimeOffset? UpdatedAt { get; set; } = null;
}