using System.Text;
using Library.Common.Services;
using Library.Infrastructure;
using Library.Infrastructure.Models;
using Library.Infrastructure.Repositories;
using Library.Infrastructure.Services;
using Library.REST;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// контролери та OpenAPI
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// LibraryContext через SQLite
builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("LibraryDb")
        ?? "Data Source=library.db"));

// ASP.NET Core Identity
builder.Services.AddIdentity<LibraryUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
})
.AddEntityFrameworkStores<LibraryContext>()
.AddDefaultTokenProviders();

// JWT аутентифікація
var jwtKey = builder.Configuration["Jwt:Key"]!;
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});

builder.Services.AddAuthorization();

// репозиторії
builder.Services.AddScoped<IRepository<BookModel>, BookRepository>();
builder.Services.AddScoped<IRepository<AuthorModel>, Repository<AuthorModel>>();
builder.Services.AddScoped<IRepository<GenreModel>, Repository<GenreModel>>();

// CRUD сервіси
builder.Services.AddScoped<ICrudServiceAsync<BookModel>, CrudServiceRepository<BookModel>>();
builder.Services.AddScoped<ICrudServiceAsync<AuthorModel>, CrudServiceRepository<AuthorModel>>();
builder.Services.AddScoped<ICrudServiceAsync<GenreModel>, CrudServiceRepository<GenreModel>>();

var app = builder.Build();

// автоматичне застосування міграцій та seed ролей при запуску
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LibraryContext>();
    db.Database.Migrate();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var role in new[] { Roles.Reader, Roles.Librarian, Roles.Admin })
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Swagger UI через CDN
    app.MapGet("/swagger", () => Results.Content("""
        <!DOCTYPE html>
        <html>
        <head>
            <title>Library REST API</title>
            <meta charset="utf-8"/>
            <link rel="stylesheet" href="https://unpkg.com/swagger-ui-dist/swagger-ui.css"/>
        </head>
        <body>
            <div id="swagger-ui"></div>
            <script src="https://unpkg.com/swagger-ui-dist/swagger-ui-bundle.js"></script>
            <script>
                SwaggerUIBundle({
                    url: '/openapi/v1.json',
                    dom_id: '#swagger-ui',
                    persistAuthorization: true
                });
            </script>
        </body>
        </html>
        """, "text/html")).ExcludeFromDescription();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
