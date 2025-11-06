using api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace api.DAL;

public class AuthDbContext(DbContextOptions<AuthDbContext> options) :
    IdentityDbContext<AuthUser>(options) {}