using Library.Common.Services;
using Library.REST.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InfraModels = Library.Infrastructure.Models;

namespace Library.REST.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GenresController : ControllerBase
{
    private readonly ICrudServiceAsync<InfraModels.GenreModel> _service;

    public GenresController(ICrudServiceAsync<InfraModels.GenreModel> service)
    {
        _service = service;
    }

    // GET api/genres
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GenreModel>>> GetAll()
    {
        var genres = await _service.ReadAllAsync();
        return Ok(genres.Select(MapToRest));
    }

    // GET api/genres/paged?page=0&amount=10
    [HttpGet("paged")]
    public async Task<ActionResult<IEnumerable<GenreModel>>> GetPaged(int page = 0, int amount = 10)
    {
        var genres = await _service.ReadAllAsync(page, amount);
        return Ok(genres.Select(MapToRest));
    }

    // GET api/genres/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GenreModel>> GetById(Guid id)
    {
        try
        {
            var genre = await _service.ReadAsync(id);
            return Ok(MapToRest(genre));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    // POST api/genres — тільки Librarian або Admin
    [HttpPost]
    [Authorize(Roles = Roles.LibrarianOrAdmin)]
    public async Task<ActionResult<GenreModel>> Create([FromBody] CreateGenreModel dto)
    {
        var genre = new InfraModels.GenreModel
        {
            GuidId = Guid.NewGuid(),
            Name = dto.Name,
            Description = dto.Description
        };

        await _service.CreateAsync(genre);
        return CreatedAtAction(nameof(GetById), new { id = genre.GuidId }, MapToRest(genre));
    }

    // PUT api/genres/{id} — тільки Librarian або Admin
    [HttpPut("{id:guid}")]
    [Authorize(Roles = Roles.LibrarianOrAdmin)]
    public async Task<IActionResult> Update(Guid id, [FromBody] GenreModel dto)
    {
        if (id != dto.Id) return BadRequest("Id у маршруті та тілі запиту не збігаються.");

        try
        {
            var genre = await _service.ReadAsync(id);

            genre.Name = dto.Name;
            genre.Description = dto.Description;

            await _service.UpdateAsync(genre);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    // DELETE api/genres/{id} — тільки Admin
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var genre = await _service.ReadAsync(id);
            await _service.RemoveAsync(genre);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    // маппінг EF-моделі → REST-модель
    private static GenreModel MapToRest(InfraModels.GenreModel g) => new()
    {
        Id = g.GuidId,
        Name = g.Name,
        Description = g.Description
    };
}
