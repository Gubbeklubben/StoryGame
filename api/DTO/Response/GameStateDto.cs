namespace api.DTO.Response;

public record GameStateDto(
    string Title,
    string Description,
    string? ImagePath,
    IEnumerable<ChoiceMinimalDto> Choices
);