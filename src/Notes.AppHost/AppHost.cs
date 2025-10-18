var builder = DistributedApplication.CreateBuilder(args);

const int NOTES_UI_PORT = 44000;

//Database
var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin(pgAdmin =>
    {
        pgAdmin.WithHostPort(5050);
    });
var database = postgres.AddDatabase("Notes");

//API Service
var apiService = builder.AddProject<Projects.Notes_ApiService>("api")
    .WithReference(database)
    .WithHttpHealthCheck("/health")
    .WithEnvironment(context =>
    {
        context.EnvironmentVariables["ALLOWED_ORIGINS"] = $"http://localhost:{NOTES_UI_PORT}";
    })
    .WaitFor(database);

// WEB UI as React application
builder.AddNpmApp(name: "ui", workingDirectory: "../notes.web")
    .WithReference(apiService)
    .WaitFor(apiService)
    .WithEnvironment(context =>
    {
        context.EnvironmentVariables["BROWSER"] = "none";
        context.EnvironmentVariables["REACT_APP_API_ENDPOINT"] = apiService.Resource.GetEndpoint("http");
    })
    .WithHttpEndpoint(port: NOTES_UI_PORT, env: "PORT")
    .WithExternalHttpEndpoints();

builder.Build().Run();