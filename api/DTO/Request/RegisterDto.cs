using System.ComponentModel.DataAnnotations;
using api.DAL;

namespace api.DTO.Request;

public record RegisterDto(
    [Required]
    [MaxLength(AuthDbContext.UserNameMaxLength)]
    string Username,
    [Required]
    string Password,
    [Required]
    [EmailAddress]
    string Email);