using System.ComponentModel.DataAnnotations;

namespace api.DTO.Request;

public record LoginDto(
    [Required]
    string Username,
    [Required]
    string Password);