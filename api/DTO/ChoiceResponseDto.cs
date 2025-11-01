using api.Models;

namespace api.DTO;

public record ChoiceResponseDto(
    int ChoiceId,
    string Text,
    IList<Statement> Statements);