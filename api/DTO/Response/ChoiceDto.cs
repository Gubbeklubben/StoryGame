using api.Models;

namespace api.DTO.Response;

public record ChoiceDto(
    int ChoiceId,
    string Text,
    IList<Statement> Statements);