using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using StoryGameMVC.Models;

namespace StoryGameMVC.DAL;

public class StoryDbContext : DbContext
{
    public StoryDbContext(DbContextOptions options) : base(options)
    {
        Database.EnsureCreated();
    }
    
    public DbSet<Story> Stories { get; set; }
    public DbSet<StoryAct> StoryActs { get; set; }
    public DbSet<GameState>  GameStates { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        ConfigureStory(modelBuilder);
        ConfigureStoryAct(modelBuilder);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);
        // Default string maxlength
        configurationBuilder
            .Properties<string>()
            .HaveMaxLength(255);
    }

    private static void ConfigureStory(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Story>()
            .HasMany(story => story.StoryActs)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Story>()
            .Property(story => story.Title)
            .IsRequired(false);
        
        modelBuilder.Entity<Story>()
            .Property(story => story.Description)
            .IsRequired(false);
        
        modelBuilder.Entity<Story>()
            .HasMany(story => story.StoryActs)
            .WithOne();
        
        modelBuilder.Entity<Story>()
            .Property(story => story.Description)
            .HasMaxLength(2000);
    }

    private static void ConfigureStoryAct(ModelBuilder modelBuilder)
    {
        var jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = false,
            IncludeFields = true
        };

        modelBuilder.Entity<StoryAct>()
            .OwnsMany(storyAct => storyAct.Choices, choice =>
            {
                choice.WithOwner();
                choice.HasKey("Text", "StoryActId");
                choice.Property(c => c.Statements)
                    .HasColumnType("text")
                    .HasConversion(
                        v => JsonSerializer.Serialize(v, jsonOptions),
                        v => JsonSerializer.Deserialize<ICollection<Statement>>(v, jsonOptions)
                             ?? Array.Empty<Statement>()
                    );
            });
        
        modelBuilder.Entity<GameState>()
            .Property(gs => gs.Environment)
            .HasColumnType("text")
            .HasConversion(
                v => JsonSerializer.Serialize(v, jsonOptions),
                v => JsonSerializer.Deserialize<Dictionary<string, bool>>(v, jsonOptions)
                     ?? new Dictionary<string, bool>()
            );

        modelBuilder.Entity<StoryAct>()
            .Property(storyAct => storyAct.Description)
            .HasMaxLength(2000);
    }
}