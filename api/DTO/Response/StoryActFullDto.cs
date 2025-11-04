namespace api.DTO.Response;

public record StoryActFullDto(
    int StoryId,
    int StoryActId, 
    string Title,
    string? Description,
    string? ImagePath,
    IList<ChoiceDto> Choices);  // IList because we want some order here eventually