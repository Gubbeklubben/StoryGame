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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Story>()
            .HasOne(story => story.RootStoryAct)
            .WithOne(); // no back ref StoryAct -> Story
        
        modelBuilder.Entity<StoryAct>()
            .HasMany(storyAct => storyAct.Links)
            .WithOne(link => link.Source)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Link>()
            .OwnsMany(link => link.Branches, branch =>
            {
                branch
                    .OwnsOne(b => b.Condition)
                    .WithOwner();  // no back ref on condition
                branch
                    .HasOne(b => b.Destination)
                    .WithMany() // no back ref
                    .HasForeignKey("DestinationId");
                branch.HasKey("LinkId", "DestinationId");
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