using Microsoft.AspNetCore.Identity;

namespace Library.Infrastructure.Models;

// користувач системи — наслідується від IdentityUser
public class LibraryUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}
