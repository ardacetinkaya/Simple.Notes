# Notes Application

A simple note-taking application built with .NET 9 and React, demonstrating modern web development practices with .NET Aspire

## Architecture

### Backend (.NET 9)
- **API Service**: RESTful API built with ASP.NET Core Minimal APIs
- **Database**: PostgreSQL with Entity Framework Core
- **Full-text Search**: PostgreSQL native search capabilities
- **Logging**: Structured logging with Microsoft.Extensions.Logging

### Frontend (React)
- **UI**: React with Bootstrap 5 for responsive design
- **State Management**: Custom hooks for API integration
- **Components**: Modular component architecture

### Orchestration
- **.NET Aspire**: Manages multi-service development and deployment
- **Service Discovery**: Automatic service-to-service communication
- **Configuration**: Centralized environment management

## Features

- ✅ Create, read, update, delete notes
- ✅ Categorize notes (work, school, kids, personal)
- ✅ Full-text search across content and categories
- ✅ Sort notes by creation date (ascending/descending)
- ✅ Responsive web interface
- ✅ Real-time error handling and validation

## Quick Start

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js 18+](https://nodejs.org/)
- [Docker](https://www.docker.com/) (for PostgreSQL)

### Running with .NET Aspire


1. **Start the application**
   ```bash
   # Run from the AppHost project
   cd src/Notes.AppHost
   dotnet run
   ```


## Project Structure

```
notes/
├── src/
│   ├── Notes.AppHost/          # .NET Aspire orchestration
│   ├── Notes.ApiService/       # Backend API
│   │   ├── Data/               # Database context and models
│   │   ├── DTOs/               # Data transfer objects
│   │   ├── Repositories/       # Data access layer
│   │   └── Extensions/         # API endpoint mappings
│   └── Notes.Web/              # React frontend
│       ├── src/
│       │   ├── components/     # React components
│       │   ├── hooks/          # Custom React hooks
│       │   └── utils/          # Utility functions
│       └── public/             # Static assets
├── infrastructure/             # AWS deployment templates
└── README.MD
```

## API Endpoints

### Notes
- `GET /v1/notes` - Get all notes (with sorting)
- `GET /v1/notes/{id}` - Get note by ID
- `GET /v1/notes/search?q={term}` - Search notes
- `POST /v1/notes` - Create new note
- `PUT /v1/notes/{id}` - Update note
- `DELETE /v1/notes/{id}` - Delete note

### Health
- `GET /health` - Application health check

## Database

The application uses PostgreSQL with Entity Framework Core migrations. Sample data is automatically seeded on first run.


## License

This project is for educational and demonstration purposes. Feel free to make it much better or destroy :)

# Coded with ❤️