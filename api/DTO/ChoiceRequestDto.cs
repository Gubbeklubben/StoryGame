using System.ComponentModel.DataAnnotations;

namespace api.DTO;

public record ChoiceRequestDto(
    [Required]
    string Text);