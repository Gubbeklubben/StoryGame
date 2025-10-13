using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace StoryGameMVC.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions options) : base(options)
    {
        Database.EnsureCreated();
    }
    
    public DbSet<Story> Stories { get; set; }
    public DbSet<StoryAct> StoryActs { get; set; }
    public DbSet<Link> Links { get; set; }
    public DbSet<GameState>  GameStates { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Story>()
            .HasOne(story => story.RootStoryAct)
            .WithOne(); // no back ref StoryAct -> Story

        modelBuilder.Entity<StoryAct>()
            .HasMany(storyAct => storyAct.Links)
            .WithOne(link => link.Source);

        modelBuilder.Entity<Link>()
            .HasOne(link => link.DefaultDestination)
            .WithMany()
            .HasForeignKey(link => link.DefaultDestinationId);

        modelBuilder.Entity<Link>()
            .HasOne(link => link.OnFalseDestination)
            .WithMany()
            .HasForeignKey(link => link.OnFalseDestinationId)
            .IsRequired(false);

        modelBuilder.Entity<Link>()
            .OwnsOne(link => link.Condition, c =>
            {
                c.WithOwner().HasForeignKey("LinkId");
            });

        modelBuilder.Entity<Link>()
            .OwnsMany(link => link.DefaultSideEffects, s =>
            {
                s.WithOwner().HasForeignKey("LinkId");
                s.HasKey("LinkId", "Name");
            });
        modelBuilder.Entity<Link>()
            .OwnsMany(link => link.OnFalseSideEffects, s =>
            {
                s.WithOwner().HasForeignKey("LinkId");
                s.HasKey("LinkId", "Name");
            });

        var jsonOptions = new JsonSerializerOptions
        { WriteIndented = false };
        
        modelBuilder.Entity<GameState>()
            .Property(gs => gs.Environment)
            .HasColumnType("text")
            .HasConversion(
                v => JsonSerializer.Serialize(v, jsonOptions),
                v => JsonSerializer.Deserialize<Dictionary<string, bool>>(
                         v, jsonOptions) ?? new Dictionary<string, bool>()
                );
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        configurationBuilder
            .Properties<string>()
            // use OnModelCreating to configure longer strings for specific props
            .HaveMaxLength(255);
    }
}