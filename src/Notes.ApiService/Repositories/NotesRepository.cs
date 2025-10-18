using Microsoft.EntityFrameworkCore;
using Notes.ApiService.Data;
using Notes.ApiService.Data.Models;

namespace Notes.ApiService.Repositories;

public class NotesRepository(NotesDbContext context) : INotesRepository
{
    public async Task<IEnumerable<Note>> GetAllAsync(string sortBy = "desc")
    {
        var query = context.Notes.AsQueryable();
        
        return sortBy.ToLower() == "desc" 
            ? await query.OrderByDescending(n => n.CreatedAt).ToListAsync()
            : await query.OrderBy(n => n.CreatedAt).ToListAsync();
    }

    public async Task<Note> CreateAsync(Note note)
    {
        note.Id = Guid.NewGuid();
        note.CreatedAt = DateTimeOffset.UtcNow;
        note.UpdatedAt = null; // Set to null on creation
        
        context.Notes.Add(note);
        await context.SaveChangesAsync();
        return note;
    }

    public async Task<Note?> UpdateAsync(Guid id, Note note)
    {
        var existingNote = await context.Notes.FindAsync(id);
        if (existingNote == null)
            return null;

        existingNote.Content = note.Content;
        existingNote.Category = note.Category;
        existingNote.UpdatedAt = DateTimeOffset.UtcNow;

        await context.SaveChangesAsync();
        return existingNote;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var note = await context.Notes.FindAsync(id);
        if (note == null)
            return false;

        context.Notes.Remove(note);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Note>> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return Enumerable.Empty<Note>();

        return await context.Notes
            .Where(n => EF.Functions.ToTsVector("english", n.Content + " " + (n.Category ?? ""))
                       .Matches(EF.Functions.ToTsQuery("english", searchTerm)))
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }
}