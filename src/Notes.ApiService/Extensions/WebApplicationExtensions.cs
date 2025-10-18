using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Notes.ApiService.Data.Models;
using Notes.ApiService.DTOs;
using Notes.ApiService.Repositories;

namespace Notes.ApiService.Extensions;

public static class WebApplicationExtensions
{
    //Extensions to have simple endpoints with minimal API for simplicity
    public static void MapNotesEndpoints(this WebApplication app)
    {
        var notesGroup = app.MapGroup("/v1")
            .WithTags("Notes")
            .WithOpenApi();

        // GET /notes - Get all notes
        notesGroup.MapGet("notes", GetAllNotes)
            .WithName("GetNotes")
            .WithSummary("Get all notes")
            .WithDescription(
                "Retrieves all notes from the database. Supports sorting by createdAt date (default: desc)");

        // GET /notes/search
        notesGroup.MapGet("notes/search", SearchNotes)
            .WithName("SearchNotes")
            .WithSummary("Search notes")
            .WithDescription("Performs full-text search across note content and categories");


        // POST /notes - Create new note
        notesGroup.MapPost("notes", CreateNote)
            .WithName("CreateNote")
            .WithSummary("Create a new note")
            .WithDescription("Creates a new note with the provided content and optional category");

        // PUT /notes/{id} - Update existing note
        notesGroup.MapPut("notes/{id:guid}", UpdateNote)
            .WithName("UpdateNote")
            .WithSummary("Update an existing note")
            .WithDescription("Updates an existing note's content and/or category");

        // DELETE /notes/{id} - Delete note
        notesGroup.MapDelete("notes/{id:guid}", DeleteNote)
            .WithName("DeleteNote")
            .WithSummary("Delete a note")
            .WithDescription("Deletes a note by its unique identifier");
    }

    public static void MapHealthEndpoints(this WebApplication app)
    {
        app.MapGet("/health", GetHealth)
            .WithName("Health")
            .WithSummary("Health check")
            .WithDescription("Returns the health status of the application")
            .WithTags("Health")
            .WithOpenApi();
    }

    #region Notes Endpoints Implementation

    private static async Task<IResult> GetAllNotes(INotesRepository repository, ILogger<Program> logger,
        string sortBy = "desc")
    {
        try
        {
            logger.LogDebug("Retrieving all notes with sort order: {SortBy}", sortBy);
            var notes = await repository.GetAllAsync(sortBy);

            if (!notes.Any())
            {
                logger.LogInformation("No notes found in the database");
                return Results.NoContent();
            }

            // Convert to DTOs
            var noteDtos = notes.Select(note => new NoteDto(
                note.Id, 
                note.Content, 
                note.Category, 
                note.CreatedAt, 
                note.UpdatedAt
            ));

            logger.LogInformation("Retrieved {NotesCount} notes successfully with sort order: {SortBy}", notes.Count(),
                sortBy);
            return Results.Ok(noteDtos);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while retrieving all notes");
            return Results.Problem($"An error occurred while retrieving notes: {ex.Message}");
        }
    }

    private static async Task<IResult> SearchNotes(string q, INotesRepository repository, ILogger<Program> logger)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(q))
                return Results.BadRequest("Search query parameter 'q' is required.");

            logger.LogDebug("Searching notes with query: {SearchQuery}", q);
            var notes = await repository.SearchAsync(q);

            if (!notes.Any())
            {
                logger.LogInformation("No notes found for search query: {SearchQuery}", q);
                return Results.NoContent();
            }

            logger.LogInformation("Found {NotesCount} notes for search query: {SearchQuery}", notes.Count(), q);
            return Results.Ok(notes.Select(n =>
                new NoteDto(n.Id, n.Content, n.Category, n.CreatedAt, n.UpdatedAt)));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while searching notes with query: {SearchQuery}", q);
            return Results.Problem($"An error occurred while searching notes: {ex.Message}");
        }
    }

    private static async Task<IResult> CreateNote(SaveNoteDto SaveNoteDto, INotesRepository repository,
        ILogger<Program> logger)
    {
        try
        {
            logger.LogDebug("Attempting to create a new note");

            var validationContext = new ValidationContext(SaveNoteDto);
            var results = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(SaveNoteDto, validationContext, results, true);
            if (!isValid)
            {
                return Results.BadRequest(results);
            }

            var note = new Note
            {
                Content = SaveNoteDto.Content,
                Category = SaveNoteDto.Category
            };

            var createdNote = await repository.CreateAsync(note);
            var result = new NoteDto(createdNote.Id, createdNote.Content, createdNote.Category, createdNote.CreatedAt,
                createdNote.UpdatedAt);

            logger.LogInformation("Successfully created note with ID: {NoteId}", createdNote.Id);
            return Results.Created($"/notes/{createdNote.Id}", result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while creating a new note");
            return Results.Problem($"An error occurred while creating the note: {ex.Message}");
        }
    }

    private static async Task<IResult> UpdateNote(Guid id, SaveNoteDto updateNoteDto, INotesRepository repository,
        ILogger<Program> logger)
    {
        try
        {
            if (id == Guid.Empty)
                return Results.BadRequest("Invalid note ID provided.");

            var validationContext = new ValidationContext(updateNoteDto);
            var results = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(updateNoteDto, validationContext, results, true);
            if (!isValid)
            {
                logger.LogWarning("Not valid Note {Errors}", results.Select(r => r.ErrorMessage));
                return Results.BadRequest(results);
            }

            var note = new Note
            {
                Content = updateNoteDto.Content,
                Category = updateNoteDto.Category
            };

            var updatedNote = await repository.UpdateAsync(id, note);

            return updatedNote is not null
                ? Results.Ok(new NoteDto(updatedNote.Id, updatedNote.Content, updatedNote.Category,
                    updatedNote.CreatedAt, updatedNote.UpdatedAt))
                : Results.NotFound($"Note with ID {id} was not found.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while updating a note {NoteId}", id);
            return Results.Problem($"An error occurred while updating the note: {ex.Message}");
        }
    }

    private static async Task<IResult> DeleteNote(Guid id, INotesRepository repository, ILogger<Program> logger)
    {
        try
        {
            logger.LogDebug("Attempting to delete note with ID: {NoteId}", id);

            if (id == Guid.Empty)
            {
                logger.LogWarning("Delete attempt with empty GUID");
                return Results.BadRequest("Invalid note ID provided.");
            }

            var deleted = await repository.DeleteAsync(id);

            if (deleted)
            {
                logger.LogInformation("Successfully deleted note with ID: {NoteId}", id);
                return Results.NoContent();
            }
            else
            {
                logger.LogWarning("Note with ID {NoteId} was not found for deletion", id);
                return Results.NotFound($"Note with ID {id} was not found.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while deleting note with ID: {NoteId}", id);
            return Results.Problem($"An error occurred while deleting the note: {ex.Message}");
        }
    }

    #endregion

    #region Health Endpoints Implementation

    private static IResult GetHealth()
    {
        try
        {
            return Results.Ok(new { Status = "Healthy", Timestamp = DateTimeOffset.UtcNow });
        }
        catch (Exception ex)
        {
            return Results.Problem($"Health check failed: {ex.Message}");
        }
    }

    #endregion
}