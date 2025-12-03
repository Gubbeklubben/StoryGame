using System.ComponentModel.DataAnnotations;
using api.DAL;
using api.Models;

namespace api.DTO.Request;

public record UpdateChoiceDto(
    [MaxLength(StoryDbContext.DefaultStringMaxLength)]
    string? Text,
    IList<Statement>?  Statements);