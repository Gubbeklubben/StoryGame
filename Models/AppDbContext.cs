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

        modelBuilder.Entity<Story>()
            .HasMany(story => story.StoryActs)
            .WithOne();

        modelBuilder.Entity<StoryAct>()
            .HasMany(storyAct => storyAct.Links)
            .WithOne(link => link.Source);

        modelBuilder.Entity<Link>()
            .HasOne(link => link.DefaultDestination)
            .WithMany()
            .HasForeignKey(link => link.DefaultDestinationId);

        modelBuilder.Entity<Link>()
            .HasOne(link => link.ConditionalDestination)
            .WithMany()
            .HasForeignKey(link => link.ConditionalDestinationId)
            .IsRequired(false);

        modelBuilder.Entity<Link>()
            .OwnsOne(link => link.Condition, c =>
            {
                c.WithOwner().HasForeignKey("LinkId");
            });

        modelBuilder.Entity<Link>()
            .OwnsMany(link => link.SideEffects, s =>
            {
                s.WithOwner().HasForeignKey("LinkId");
                s.HasKey("LinkId", "Name");
            });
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