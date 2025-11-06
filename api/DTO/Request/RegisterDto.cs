using System.ComponentModel.DataAnnotations;

namespace api.DTO.Request;

public record RegisterDto(
    [Required]
    string Username,
    [Required]
    string Password,
    [Required]
    [EmailAddress]
    string Email);