using Notes.ApiService.Data.Models;

namespace Notes.ApiService.Repositories;

public interface INotesRepository
{
    Task<IEnumerable<Note>> GetAllAsync(string sortBy = "asc");
    Task<Note> CreateAsync(Note note);
    Task<Note?> UpdateAsync(Guid id, Note note);
    Task<bool> DeleteAsync(Guid id);
    Task<IEnumerable<Note>> SearchAsync(string term);
}