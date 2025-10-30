using System.Text.Json;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.DAL;

public class StoryDbContext(DbContextOptions options) : DbContext(options)
{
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
            .HasOne(gs => gs.CurrentAct)
            .WithMany()
            .HasForeignKey("CurrentActId");
        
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
            .WithOne()
            .HasForeignKey(act => act.StoryId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<Story>()
            .Property(story => story.Description)
            .IsRequired(false)
            .HasMaxLength(2000);
    }

    private static void ConfigureStoryAct(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StoryAct>()
            .HasMany(storyAct => storyAct.Choices)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<StoryAct>()
            .Property(storyAct => storyAct.Description)
            .IsRequired(false)
            .HasMaxLength(2000);
        
        modelBuilder.Entity<Choice>()
            .Property(c => c.Statements)
            .HasColumnType("text")
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<ICollection<Statement>>(v, JsonOptions)
                     ?? Array.Empty<Statement>());
    }
}