using api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace api.DAL;

public class AuthDbContext(DbContextOptions<AuthDbContext> options) :
    IdentityDbContext<User>(options)
{
    public const int UserNameMaxLength = 32;
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<User>()
            .Property(u => u.UserName)
            .HasMaxLength(UserNameMaxLength)
            .IsRequired();
    }
}