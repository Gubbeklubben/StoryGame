namespace api.DTO.Response;

public record StoryFullDto(
    int StoryId,
    string Title,
    string? Description,
    int? RootStoryActId);