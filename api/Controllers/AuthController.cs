using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using api.DTO.Request;
using api.DTO.Response;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    UserManager<AuthUser> userManager,
    IConfiguration config,
    ILogger<AuthController> logger) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var user = new AuthUser { UserName = dto.Username, Email = dto.Email, };
        var result = await userManager.CreateAsync(user, dto.Password);

        if (result.Succeeded)
            return Created();
        
        return BadRequest(new
        {
            title = "Account creation failed.",
            errors = result.Errors.Select(e => e.Description).ToArray(),
        });
    }

    [HttpPost("login")]
    public async Task<ActionResult<string>> Login([FromBody] LoginDto dto)
    {
        var user = await userManager.FindByNameAsync(dto.Username);
        // ReSharper disable once InvertIf
        if (user != null && await userManager.CheckPasswordAsync(user, dto.Password))
        {
            var token = GenerateJwtToken(user);
            return Ok(token);
        }
        logger.LogWarning("Login not authorized for {username}", dto.Username);
        return Unauthorized();
    }

    [Authorize]
    [HttpGet("userinfo")]
    public async Task<ActionResult<UserInfoDto>> UserInfo()
    {
        var user = await userManager.GetUserAsync(HttpContext.User);
        if (user is null)
            return Unauthorized();

        var roles = await userManager.GetRolesAsync(user);

        var userDto = new UserInfoDto(
            user.UserName!,
            roles);

        return Ok(userDto);
    }

    private string GenerateJwtToken(AuthUser user)
    {
        var jwtKey = config["Jwt:Key"];

        if (string.IsNullOrEmpty(jwtKey))
            throw new InvalidOperationException("JWT key is missing from configuration.");

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        Claim[] claims = [
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()),
        ];

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(120),
            signingCredentials: credentials
        );

        logger.LogInformation("[AuthAPIController] JWT token created for {@username}", user.UserName);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}