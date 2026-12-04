using Library.Common.Services;
using Library.REST.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InfraModels = Library.Infrastructure.Models;
using Library.Infrastructure.Repositories;
using static Library.REST.Roles;

namespace Library.REST.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly ICrudServiceAsync<InfraModels.BookModel> _service;
    private readonly IRepository<InfraModels.AuthorModel> _authorRepo;
    private readonly IRepository<InfraModels.GenreModel> _genreRepo;

    public BooksController(
        ICrudServiceAsync<InfraModels.BookModel> service,
        IRepository<InfraModels.AuthorModel> authorRepo,
        IRepository<InfraModels.GenreModel> genreRepo)
    {
        _service = service;
        _authorRepo = authorRepo;
        _genreRepo = genreRepo;
    }

    // GET api/books
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookModel>>> GetAll()
    {
        var books = await _service.ReadAllAsync();
        return Ok(books.Select(MapToRest));
    }

    // GET api/books/paged?page=0&amount=10
    [HttpGet("paged")]
    public async Task<ActionResult<IEnumerable<BookModel>>> GetPaged(int page = 0, int amount = 10)
    {
        var books = await _service.ReadAllAsync(page, amount);
        return Ok(books.Select(MapToRest));
    }

    // GET api/books/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BookModel>> GetById(Guid id)
    {
        try
        {
            var book = await _service.ReadAsync(id);
            return Ok(MapToRest(book));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    // POST api/books — тільки Librarian або Admin
    [HttpPost]
    [Authorize(Roles = Roles.LibrarianOrAdmin)]
    public async Task<ActionResult<BookModel>> Create([FromBody] CreateBookModel dto)
    {
        var authors = await _authorRepo.GetAllAsync();
        var author = authors.FirstOrDefault(a => a.GuidId == dto.AuthorId);
        if (author is null) return BadRequest($"Автора з Id={dto.AuthorId} не знайдено.");

        var genres = await _genreRepo.GetAllAsync();
        var genre = genres.FirstOrDefault(g => g.GuidId == dto.GenreId);
        if (genre is null) return BadRequest($"Жанру з Id={dto.GenreId} не знайдено.");

        var book = new InfraModels.BookModel
        {
            GuidId = Guid.NewGuid(),
            Title = dto.Title,
            Isbn = dto.Isbn,
            PublishedYear = dto.PublishedYear,
            Price = dto.Price,
            AuthorId = author.Id,
            GenreId = genre.Id
        };

        await _service.CreateAsync(book);
        return CreatedAtAction(nameof(GetById), new { id = book.GuidId }, MapToRest(book));
    }

    // PUT api/books/{id} — тільки Librarian або Admin
    [HttpPut("{id:guid}")]
    [Authorize(Roles = Roles.LibrarianOrAdmin)]
    public async Task<IActionResult> Update(Guid id, [FromBody] BookModel dto)
    {
        if (id != dto.Id) return BadRequest("Id у маршруті та тілі запиту не збігаються.");

        try
        {
            var book = await _service.ReadAsync(id);

            var authors = await _authorRepo.GetAllAsync();
            var author = authors.FirstOrDefault(a => a.GuidId == dto.AuthorId);
            if (author is null) return BadRequest($"Автора з Id={dto.AuthorId} не знайдено.");

            var genres = await _genreRepo.GetAllAsync();
            var genre = genres.FirstOrDefault(g => g.GuidId == dto.GenreId);
            if (genre is null) return BadRequest($"Жанру з Id={dto.GenreId} не знайдено.");

            book.Title = dto.Title;
            book.Isbn = dto.Isbn;
            book.PublishedYear = dto.PublishedYear;
            book.Price = dto.Price;
            book.AuthorId = author.Id;
            book.GenreId = genre.Id;

            await _service.UpdateAsync(book);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    // DELETE api/books/{id} — тільки Admin
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var book = await _service.ReadAsync(id);
            await _service.RemoveAsync(book);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    // маппінг EF-моделі → REST-модель
    private static BookModel MapToRest(InfraModels.BookModel b) => new()
    {
        Id = b.GuidId,
        Title = b.Title,
        Isbn = b.Isbn,
        PublishedYear = b.PublishedYear,
        Price = b.Price,
        AuthorId = b.Author?.GuidId ?? Guid.Empty,
        GenreId = b.Genre?.GuidId ?? Guid.Empty
    };
}
