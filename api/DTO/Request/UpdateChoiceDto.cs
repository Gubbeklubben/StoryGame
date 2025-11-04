using System.ComponentModel.DataAnnotations;
using api.DAL;
using api.Models;

namespace api.DTO.Request;

public record UpdateChoiceDto(
    [Required]
    [MaxLength(StoryDbContext.DefaultStringMaxLength)]
    string? Text,
    IList<Statement>?  Statements);