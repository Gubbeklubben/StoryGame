namespace api.DTO.Response;

public record StoryMinimalDto(
    int StoryId,
    string Title,
    string? Description);