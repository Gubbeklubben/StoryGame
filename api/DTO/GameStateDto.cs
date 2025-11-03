namespace api.DTO;

public record GameStateDto(
    string Title,
    string Description,
    string? ImagePath,
    IEnumerable<ChoiceResponseDto> Choices
);