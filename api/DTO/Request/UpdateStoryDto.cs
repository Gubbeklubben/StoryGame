using System.ComponentModel.DataAnnotations;
using api.DAL;

namespace api.DTO.Request;

public record UpdateStoryDto(
    [MaxLength(StoryDbContext.DefaultStringMaxLength)]
    string? Title,
    
    [MaxLength(StoryDbContext.DescriptionMaxLength)]
    string? Description,
    
    int? RootStoryActId);