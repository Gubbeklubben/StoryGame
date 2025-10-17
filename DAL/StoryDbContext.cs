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
    
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = false,
        IncludeFields = true
    };

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        ConfigureStory(modelBuilder);
        ConfigureStoryAct(modelBuilder);
        
        modelBuilder.Entity<GameState>()
            .Property(gs => gs.Environment)
            .HasColumnType("text")
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Dictionary<string, bool>>(v, JsonOptions)
                     ?? new Dictionary<string, bool>()
            );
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
            .WithOne(act => act.Story)
            .HasForeignKey(act => act.StoryId)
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
        modelBuilder.Entity<StoryAct>()
            .OwnsMany(storyAct => storyAct.Choices, choice =>
            {
                choice.WithOwner();
                choice.HasKey("Text", "StoryActId");
                choice.Property(c => c.Statements)
                    .HasColumnType("text")
                    .HasConversion(
                        v => JsonSerializer.Serialize(v, JsonOptions),
                        v => JsonSerializer.Deserialize<ICollection<Statement>>(v, JsonOptions)
                             ?? Array.Empty<Statement>()
                    );
            });

        modelBuilder.Entity<StoryAct>()
            .Property(storyAct => storyAct.Description)
            .HasMaxLength(2000);
    }
}