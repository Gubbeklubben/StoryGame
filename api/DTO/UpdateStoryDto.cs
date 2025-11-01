using System.ComponentModel.DataAnnotations;
using api.DAL;

namespace api.DTO;

public record UpdateStoryDto(
    [MaxLength(StoryDbContext.DefaultStringMaxLength)]
    string? Title,
    
    [MaxLength(StoryDbContext.DescriptionMaxLength)]
    string? Description);