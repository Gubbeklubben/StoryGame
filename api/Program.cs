using api.DAL;
using api.Handlers;
using api.Services;
using Microsoft.EntityFrameworkCore;
using StoryGameMVC.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        {
            // Include statement/expression fields
            options.JsonSerializerOptions.IncludeFields = true;
            options.JsonSerializerOptions.WriteIndented = false;
        }
    );
builder.Services.AddDbContext<StoryDbContext>(options =>
{
    options.UseSqlite(
        builder.Configuration.GetConnectionString("AppDbContext"));
});

// Application services
builder.Services.AddScoped<IUploadService, UploadService>();
builder.Services.AddScoped<IGameEngine, GameEngine>();
builder.Services.AddScoped<IStoryRepository, StoryRepository>();
builder.Services.AddScoped<IGameStateRepository, GameStateRepository>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

const string CorsPolicyName = "AllowReactApp";
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicyName,
        policy =>
        {
            policy.WithOrigins("http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});

var app = builder.Build();
DbSeed.Seed(app);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Use CORS before MapControllers or endpoints
app.UseCors(CorsPolicyName);
app.UseAuthorization();
app.MapControllers();

app.Run();