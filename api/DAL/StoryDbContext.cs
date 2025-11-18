using System.Text.Json;
using api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace api.DAL;

public class StoryDbContext(DbContextOptions<StoryDbContext> options) : DbContext(options)
{
    public const int DefaultStringMaxLength = 255;
    public const int DescriptionMaxLength = 2000;

    public DbSet<Story> Stories { get; set; }
    public DbSet<StoryAct> StoryActs { get; set; }
    public DbSet<Choice> Choices { get; set; }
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
        ConfigureChoice(modelBuilder);
        ConfigureGameState(modelBuilder);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);
        // Default string maxlength
        configurationBuilder
            .Properties<string>()
            .HaveMaxLength(DefaultStringMaxLength);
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
            .HasMaxLength(DescriptionMaxLength);
    }

    private static void ConfigureStoryAct(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StoryAct>()
            .HasMany(storyAct => storyAct.Choices)
            .WithOne(choice => choice.StoryAct)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<StoryAct>()
            .Property(storyAct => storyAct.Description)
            .IsRequired(false)
            .HasMaxLength(DescriptionMaxLength);
    }

    private static void ConfigureChoice(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Choice>()
            .Property(c => c.Statements)
            .HasColumnType("text")
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<IList<Statement>>(v, JsonOptions)
                     ?? new List<Statement>(),
                // https://learn.microsoft.com/en-us/ef/core/modeling/value-comparers?tabs=ef5
                new ValueComparer<IList<Statement>>(
                    (c1, c2) => (c1 == null && c2 == null) || 
                                (c1 != null && c2 != null && c1.SequenceEqual(c2)),
                    c => c.Aggregate(0,  (a, v) => HashCode.Combine(a, v.GetHashCode())),
                    c => c.ToList()));
    }

    private static void ConfigureGameState(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GameState>()
            .HasOne(gs => gs.CurrentAct)
            .WithMany()
            .HasForeignKey("CurrentActId");
        
        modelBuilder.Entity<GameState>()
            .HasIndex(gs => gs.AuthUserId);

        modelBuilder.Entity<GameState>()
            .Property(gs => gs.Environment)
            .HasColumnType("text")
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Dictionary<string, bool>>(v,
                         JsonOptions)
                     ?? new Dictionary<string, bool>(),
                new EnvironmentValueComparer());
    }
}