using System.ComponentModel.DataAnnotations;

namespace api.DTO.Request;

public record ExecuteChoiceDto(
    [Required]
    string Text);