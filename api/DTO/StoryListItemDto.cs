namespace api.DTO;

public record StoryListItemDto(
    int StoryId,
    string Title,
    string? Description);