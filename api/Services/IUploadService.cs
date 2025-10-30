using StoryGameMVC.Services;

namespace api.Services;

public interface IUploadService
{
    Task<string> UploadAsync(IFormFile file, UploadOptions options);

    Task<string> UploadImageAsync(IFormFile file);
}