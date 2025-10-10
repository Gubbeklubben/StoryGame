using Microsoft.AspNetCore.Mvc;
using StoryGameMVC.Models;

namespace StoryGameMVC.Controllers;

public class BuildController : Controller
{
    private readonly AppDbContext _context;

    public BuildController(AppDbContext context)
    {
        _context = context;
    }

    // Eksempel: liste alle historiar
    public IActionResult Index()
    {
        var stories = _context.Stories.ToList();
        return View(stories);
    }

    // Legg til fleire handlingar for å opprette, redigere og slette historier, story acts og lenker




    // Upload image action
    [HttpPost]
    public async Task<IActionResult> UploadImage(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded.");

        // Validate MIME type
        if (!file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            return BadRequest("Only image files are allowed.");

        // Validate extension
        var permittedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (string.IsNullOrEmpty(extension) || !permittedExtensions.Contains(extension))
            return BadRequest(
                $"Invalid image file extension. " +
                $"Permitted extensions: {string.Join(", ", permittedExtensions)}"
            );

        // Determine uploads path
        var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
        if (!Directory.Exists(uploadsPath))
            Directory.CreateDirectory(uploadsPath);

        // Generate a unique filename and ensure it doesn't already exist
        string newFileName;
        string filePath;
        do
        {
            newFileName = $"{Guid.NewGuid()}{extension}";
            filePath = Path.Combine(uploadsPath, newFileName);
        }
        while (System.IO.File.Exists(filePath));

        // Save the file
        using (var stream = new FileStream(filePath, FileMode.CreateNew))
        {
            await file.CopyToAsync(stream);
        }

        var fileUrl = $"/uploads/{newFileName}";
        return Ok(new { filePath = fileUrl });
    }
}