namespace api.DTO.Response;

public record UserInfoDto(
    string Username,
    IEnumerable<string> Roles);