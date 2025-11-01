namespace api.DTO;

public record StoryFullResponseDto(
    int StoryId,
    string Title,
    string? Description,
    IEnumerable<StoryActMinimalResponseDto> StoryActs,
    int? RootStoryActId);