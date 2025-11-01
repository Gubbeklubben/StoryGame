using System.ComponentModel.DataAnnotations;
using api.DAL;

namespace api.DTO;

public record CreateChoiceDto(
    [Required]
    [MaxLength(StoryDbContext.DefaultStringMaxLength)]
    string Text);