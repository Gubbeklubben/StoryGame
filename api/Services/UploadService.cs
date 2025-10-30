using api.Services;

namespace StoryGameMVC.Services;

public class UploadService : IUploadService
{
    private const string UploadsDirectory = "uploads";
    private readonly string _uploadsPath;

    public UploadService(IWebHostEnvironment env)
    {
        _uploadsPath = Path.Combine(env.WebRootPath, UploadsDirectory);
        if (!Directory.Exists(_uploadsPath))
            Directory.CreateDirectory(_uploadsPath);
    }

    public async Task<string> UploadAsync(IFormFile file, UploadOptions options)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("No file uploaded.");

        // Validate MIME type
        if (options.AllowedMimeTypes.Length != 0 &&
            !options.AllowedMimeTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "File type not allowed. Allowed file types: " +
                string.Join(", ", options.AllowedMimeTypes)
            );
        }

        // Validate extension
        var extension = Path.GetExtension(file.FileName);
        if (options.AllowedExtensions.Length != 0 &&
            !options.AllowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "File extension not allowed. Allowed file extensions: " +
                string.Join(", ", options.AllowedExtensions)
            );
        }

        string newFileName;
        string filePath;
        do
        {
            newFileName = $"{Guid.NewGuid()}{extension}";
            filePath = Path.Combine(_uploadsPath, newFileName);
        }
        while (File.Exists(filePath));

        await using (var stream = new FileStream(filePath, FileMode.CreateNew))
        {
            await file.CopyToAsync(stream);
        }

        return $"/{UploadsDirectory}/{newFileName}";
    }

    public async Task<string> UploadImageAsync(IFormFile file)
    {
        return await UploadAsync(file, new UploadOptions
        {
            AllowedExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"],
            AllowedMimeTypes = ["image/jpeg", "image/png", "image/gif", "image/webp"]
        });
    }
}
