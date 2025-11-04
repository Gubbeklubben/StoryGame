using System.ComponentModel.DataAnnotations;
using api.DAL;

namespace api.DTO.Request;

public record CreateChoiceDto(
    [Required]
    [MaxLength(StoryDbContext.DefaultStringMaxLength)]
    string Text);