using Microsoft.EntityFrameworkCore;
using Notes.ApiService.Data;
using Notes.ApiService.Extensions;
using Notes.ApiService.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddProblemDetails();

builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("Notes") ??
                       throw new InvalidOperationException("Notes database connection string is not configured.");


builder.Services.AddDbContext<NotesDbContext>(options =>
{
    options.UseNpgsql(connectionString);
    options.EnableSensitiveDataLogging(builder.Environment.IsDevelopment());
    options.EnableDetailedErrors(builder.Environment.IsDevelopment());
});

builder.Services.AddScoped<INotesRepository, NotesRepository>();


// Add CORS for React app
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins(builder.Configuration["ALLOWED_ORIGINS"] ??
                           throw new InvalidOperationException("ALLOWED_ORIGINS is not configured."))
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();
var logger = app.Services.GetRequiredService<ILogger<Program>>();

//Do initial DB setup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<NotesDbContext>();
    logger.LogDebug("Ensuring database is created and up to date with migrations.");
    await dbContext.Database.EnsureCreatedAsync();
    logger.LogDebug("Ensuring database is created.");

    // Add full-text search index for better search
    try
    {
        logger.LogDebug("Creating full-text search index if it doesn't exist.");
        await dbContext.Database.ExecuteSqlRawAsync(@"
            CREATE INDEX IF NOT EXISTS ix_notes_fulltext_search 
            ON ""Notes"" 
            USING gin(to_tsvector('english', coalesce(""Content"", '') || ' ' || coalesce(""Category"", '')))
        ");
        logger.LogDebug("Full-text search index created successfully.");

        //TODO:Revise when application's query performance are much more important
        //TSVector can be alternative for better queries
        //- But additional storage
        //- Memory usage increase
        //- Update is slower so might good more search than update
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Could not create full-text search index. It might already exist.");
    }
}

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowReactApp");

// Map API endpoints using extension methods
app.MapNotesEndpoints();
app.MapHealthEndpoints();
app.MapDefaultEndpoints();

app.Run();