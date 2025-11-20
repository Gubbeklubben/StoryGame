namespace api.DTO.Response;

public record ActFullDto(
    int StoryId,
    int ActId, 
    string Title,
    string? Description,
    string? ImagePath,
    IList<ChoiceDto> Choices);  // IList because we want some order here eventually