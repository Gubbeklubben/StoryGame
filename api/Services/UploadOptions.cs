namespace StoryGameMVC.Services;

public class UploadOptions
{
    public string[] AllowedExtensions { get; set; } = [];
    public string[] AllowedMimeTypes { get; set; } = [];
}