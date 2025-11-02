namespace api.DTO;

public record ChoiceResponseDto(string Text);

public record GameStateDto(
    string Title,
    string Description,
    string? ImagePath,
    IEnumerable<ChoiceResponseDto> Choices
);