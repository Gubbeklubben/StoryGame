using api.Models;

namespace api.DTO;

// Pretty much equal to a StoryAct itself. We'll see if we keep it or not
public record StoryActFullResponseDto(
    int StoryId,
    int StoryActId, 
    string Title,
    string? Description,
    string? ImagePath,
    IEnumerable<Choice> Choices);