using Microsoft.EntityFrameworkCore;
using Notes.ApiService.Data.Models;

namespace Notes.ApiService.Data;

public class NotesDbContext : DbContext
{
    public NotesDbContext(DbContextOptions<NotesDbContext> options) : base(options)
    {
    }
    
    public DbSet<Note> Notes { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Note>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Content).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            // Add index for better query performance
            entity.HasIndex(e => e.CreatedAt);
            entity.HasIndex(e => e.Category);
        });
        
             // Seed data
        var seedNotes = new[]
        {
            new Note
            {
                Id = Guid.CreateVersion7(),
                Content = "Complete quarterly budget review and prepare presentation for the board meeting next week.",
                Category = "work",
                CreatedAt = DateTime.UtcNow.AddDays(-15)
            },
            new Note
            {
                Id = Guid.CreateVersion7(),
                Content = "Study for the final exam in Advanced Mathematics. Review chapters 8-12 and practice integration problems.",
                Category = "school",
                CreatedAt = DateTime.UtcNow.AddDays(-10)
            },
            new Note
            {
                Id = Guid.CreateVersion7(),
                Content = "Pick up Emma from soccer practice at 4 PM and don't forget to bring her water bottle and snacks.",
                Category = "kids",
                CreatedAt = DateTime.UtcNow.AddDays(-7)
            },
            new Note
            {
                Id = Guid.CreateVersion7(),
                Content = "Remember to buy groceries: milk, bread, eggs, bananas, and chicken for dinner tomorrow.",
                Category = null, // No category
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow.AddDays(-4)
            },
            new Note
            {
                Id = Guid.CreateVersion7(),
                Content = "Schedule team standup meetings for next sprint and update project timeline in Jira.",
                Category = "work",
                CreatedAt = DateTime.UtcNow.AddDays(-3)
            },
            new Note
            {
                Id = Guid.CreateVersion7(),
                Content = "Call mom and dad to check in. It's been too long since we last talked properly.",
                Category = null, // No category
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            },
            // Additional 10 notes with longer content and common topics
            new Note
            {
                Id = Guid.CreateVersion7(),
                Content = @"JavaScript Project Ideas for Portfolio:

• Build a React Notes Application with full-text search
• Create a Node.js REST API with Express and PostgreSQL
• Develop a real-time chat application using WebSockets
• Design a responsive e-commerce website with payment integration
• Build a task management system with drag-and-drop functionality

All projects should demonstrate modern JavaScript frameworks and best practices.",
                Category = "coding",
                CreatedAt = DateTime.UtcNow.AddDays(-20)
            },
            new Note
            {
                Id = Guid.CreateVersion7(),
                Content = @"Weekly Team Meeting Agenda - Sprint Planning:

1. Review previous sprint deliverables
2. Discuss JavaScript framework migration (React vs Vue)
3. Database optimization for search functionality
4. Code review process improvements
5. Team capacity planning for next quarter

Action items: Update project timeline and assign JavaScript tasks to developers.",
                Category = "work",
                CreatedAt = DateTime.UtcNow.AddDays(-18)
            },
            new Note
            {
                Id = Guid.CreateVersion7(),
                Content = @"Database Design Best Practices:

• Always use proper indexing for search queries
• Implement full-text search for text-heavy applications
• PostgreSQL offers excellent search capabilities with tsvector
• Consider database normalization vs denormalization trade-offs
• Regular backup and maintenance schedules are crucial

Remember to test database performance with realistic data volumes.",
                Category = "coding",
                CreatedAt = DateTime.UtcNow.AddDays(-16)
            },
            new Note
            {
                Id = Guid.CreateVersion7(),
                Content = @"Recipe: Chicken and Vegetable Stir Fry

Ingredients:
• 2 lbs chicken breast, sliced
• 2 cups mixed vegetables (broccoli, carrots, snap peas)
• 3 tbsp soy sauce
• 2 tbsp olive oil
• 1 tsp garlic powder

Instructions:
1. Heat oil in large pan
2. Cook chicken until golden brown
3. Add vegetables and stir fry for 5 minutes
4. Season with soy sauce and garlic

Perfect for weeknight dinners when you want something healthy and quick!",
                Category = "cooking",
                CreatedAt = DateTime.UtcNow.AddDays(-14)
            },
            new Note
            {
                Id = Guid.CreateVersion7(),
                Content = @"Morning Routine Optimization:

Current routine takes too long. Need to streamline:
• Prepare clothes the night before
• Set up coffee machine with timer
• Keep work laptop and charger in same spot
• Review daily goals while having breakfast
• Leave house by 8:15 AM to avoid traffic

Goal: Reduce morning prep time from 45 minutes to 30 minutes.",
                Category = "personal",
                CreatedAt = DateTime.UtcNow.AddDays(-12)
            },
            new Note
            {
                Id = Guid.CreateVersion7(),
                Content = @"React Component Architecture for Large Applications:

Key principles to follow:
• Component composition over inheritance
• Props drilling vs Context API usage
• Custom hooks for shared logic
• Proper state management with Redux or Zustand
• TypeScript integration for better code quality

The Notes application is a perfect example of clean React architecture with proper component separation.",
                Category = "coding",
                CreatedAt = DateTime.UtcNow.AddDays(-11)
            },
            new Note
            {
                Id = Guid.CreateVersion7(),
                Content = @"Kids Activity Planning - Weekend:

Saturday:
• Emma: Soccer game at 10 AM (bring orange slices)
• Jake: Piano lesson at 2 PM
• Family movie night - let kids choose

Sunday:
• Visit grandparents (bring photo album)
• Playground if weather is good
• Meal prep for next week

Note: Check soccer schedule for any changes and confirm piano lesson time.",
                Category = "kids",
                CreatedAt = DateTime.UtcNow.AddDays(-9)
            },
            new Note
            {
                Id = Guid.CreateVersion7(),
                Content = @"Full-Text Search Implementation Notes:

PostgreSQL provides excellent search capabilities:
• Use tsvector and tsquery for advanced search
• GIN indexes dramatically improve search performance
• Consider stemming and language-specific configurations
• Ranking and highlighting search results enhances user experience

Our current search functionality in the Notes API demonstrates these concepts perfectly. The database indexing strategy makes even complex searches lightning fast.",
                Category = "coding",
                CreatedAt = DateTime.UtcNow.AddDays(-6)
            },
            new Note
            {
                Id = Guid.CreateVersion7(),
                Content = @"Project Management Best Practices:

Team Communication:
• Daily standup meetings (15 minutes max)
• Weekly retrospectives for continuous improvement
• Clear task assignment and timeline tracking
• Regular code reviews and knowledge sharing

Tools we're using:
• Jira for task management
• Git for version control
• Slack for team communication
• Documentation in Confluence

The JavaScript migration project is following these practices and showing great results.",
                Category = "work",
                CreatedAt = DateTime.UtcNow.AddDays(-4)
            },
            new Note
            {
                Id = Guid.CreateVersion7(),
                Content = @"Meal Planning for Busy Weeks:

Monday: Chicken stir fry (using leftover vegetables)
Tuesday: Pasta with homemade tomato sauce
Wednesday: Tacos with ground turkey
Thursday: Chicken curry with rice
Friday: Pizza night (order takeout)

Prep Sunday:
• Wash and chop all vegetables
• Cook rice and chicken in bulk
• Prepare sauce and marinades

This system saves 2 hours during weekdays and ensures healthy meals for the family.",
                Category = "cooking",
                CreatedAt = DateTime.UtcNow.AddDays(-2)
            },
            new Note
            {
                Id = Guid.CreateVersion7(),
                Content = @"Learning Goals for Q4:

Technical Skills:
• Master advanced React patterns and hooks
• Deep dive into PostgreSQL optimization
• Learn TypeScript for better code quality
• Explore microservices architecture

Personal Development:
• Improve team leadership skills
• Better work-life balance strategies
• Public speaking and presentation skills

The Notes application project has been excellent for practicing React and database concepts. Need to add TypeScript next.",
                Category = "personal",
                CreatedAt = DateTime.UtcNow.AddHours(-6)
            }
        };

        modelBuilder.Entity<Note>().HasData(seedNotes);
    }
}