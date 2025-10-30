namespace api.DTO;

public record GameStateDto(
    string StoryActTitle,
    string StoryActDescription,
    IEnumerable<string> Choices);
    