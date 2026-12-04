using Library.Common.Services;
using Library.REST.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InfraModels = Library.Infrastructure.Models;

namespace Library.REST.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly ICrudServiceAsync<InfraModels.AuthorModel> _service;

    public AuthorsController(ICrudServiceAsync<InfraModels.AuthorModel> service)
    {
        _service = service;
    }

    // GET api/authors
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorModel>>> GetAll()
    {
        var authors = await _service.ReadAllAsync();
        return Ok(authors.Select(MapToRest));
    }

    // GET api/authors/paged?page=0&amount=10
    [HttpGet("paged")]
    public async Task<ActionResult<IEnumerable<AuthorModel>>> GetPaged(int page = 0, int amount = 10)
    {
        var authors = await _service.ReadAllAsync(page, amount);
        return Ok(authors.Select(MapToRest));
    }

    // GET api/authors/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AuthorModel>> GetById(Guid id)
    {
        try
        {
            var author = await _service.ReadAsync(id);
            return Ok(MapToRest(author));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    // POST api/authors — тільки Librarian або Admin
    [HttpPost]
    [Authorize(Roles = Roles.LibrarianOrAdmin)]
    public async Task<ActionResult<AuthorModel>> Create([FromBody] CreateAuthorModel dto)
    {
        var author = new InfraModels.AuthorModel
        {
            GuidId = Guid.NewGuid(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Pseudonym = dto.Pseudonym,
            BirthYear = dto.BirthYear,
            Biography = dto.Biography
        };

        await _service.CreateAsync(author);
        return CreatedAtAction(nameof(GetById), new { id = author.GuidId }, MapToRest(author));
    }

    // PUT api/authors/{id} — тільки Librarian або Admin
    [HttpPut("{id:guid}")]
    [Authorize(Roles = Roles.LibrarianOrAdmin)]
    public async Task<IActionResult> Update(Guid id, [FromBody] AuthorModel dto)
    {
        if (id != dto.Id) return BadRequest("Id у маршруті та тілі запиту не збігаються.");

        try
        {
            var author = await _service.ReadAsync(id);

            author.FirstName = dto.FirstName;
            author.LastName = dto.LastName;
            author.Email = dto.Email;
            author.Pseudonym = dto.Pseudonym;
            author.BirthYear = dto.BirthYear;
            author.Biography = dto.Biography;

            await _service.UpdateAsync(author);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    // DELETE api/authors/{id} — тільки Admin
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var author = await _service.ReadAsync(id);
            await _service.RemoveAsync(author);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    // маппінг EF-моделі → REST-модель
    private static AuthorModel MapToRest(InfraModels.AuthorModel a) => new()
    {
        Id = a.GuidId,
        FirstName = a.FirstName,
        LastName = a.LastName,
        Email = a.Email,
        Pseudonym = a.Pseudonym,
        BirthYear = a.BirthYear,
        Biography = a.Biography
    };
}
