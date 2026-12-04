namespace Library.REST.Models;

// модель реєстрації нового користувача
public class RegisterModel
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}

// модель входу
public class LoginModel
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

// відповідь з JWT токеном
public class TokenResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime Expires { get; set; }
    public string Role { get; set; } = string.Empty;
}
