using Library.Common.Services;
using Library.Infrastructure;
using Library.Infrastructure.Models;
using Library.Infrastructure.Repositories;
using Library.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// контролери та OpenAPI (вбудований .NET 9)
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// LibraryContext через SQLite
builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("LibraryDb")
        ?? "Data Source=library.db"));

// репозиторії (BookRepository — з eager loading Author та Genre)
builder.Services.AddScoped<IRepository<BookModel>, BookRepository>();
builder.Services.AddScoped<IRepository<AuthorModel>, Repository<AuthorModel>>();
builder.Services.AddScoped<IRepository<GenreModel>, Repository<GenreModel>>();

// CRUD сервіси через DI
builder.Services.AddScoped<ICrudServiceAsync<BookModel>, CrudServiceRepository<BookModel>>();
builder.Services.AddScoped<ICrudServiceAsync<AuthorModel>, CrudServiceRepository<AuthorModel>>();
builder.Services.AddScoped<ICrudServiceAsync<GenreModel>, CrudServiceRepository<GenreModel>>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // OpenAPI JSON доступний на /openapi/v1.json
    app.MapOpenApi();

    // Swagger UI через CDN — доступний на /swagger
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
                SwaggerUIBundle({ url: '/openapi/v1.json', dom_id: '#swagger-ui' });
            </script>
        </body>
        </html>
        """, "text/html")).ExcludeFromDescription();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
