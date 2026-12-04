using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Library.Infrastructure.Models;
using Library.REST.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Library.REST.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<LibraryUser> _userManager;
    private readonly IConfiguration _config;

    public AuthController(UserManager<LibraryUser> userManager, IConfiguration config)
    {
        _userManager = userManager;
        _config = config;
    }

    // POST api/auth/register — реєстрація (роль Reader за замовчуванням)
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterModel dto)
    {
        var user = new LibraryUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        // новий користувач отримує роль Reader
        await _userManager.AddToRoleAsync(user, Roles.Reader);

        return Ok(new { message = "Реєстрацію успішно завершено." });
    }

    // POST api/auth/login — вхід, повертає JWT токен
    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login([FromBody] LoginModel dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            return Unauthorized(new { message = "Невірний email або пароль." });

        var roles = await _userManager.GetRolesAsync(user);
        var token = GenerateJwtToken(user, roles);

        return Ok(token);
    }

    // генерація JWT токену з claims користувача та його ролями
    private TokenResponse GenerateJwtToken(LibraryUser user, IList<string> roles)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:ExpiresInMinutes"]!));

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(ClaimTypes.Name, user.UserName!)
        };

        // додаємо всі ролі у токен
        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        return new TokenResponse
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Expires = expires,
            Role = string.Join(", ", roles)
        };
    }
}
