namespace Library.REST.Models;

// REST-модель жанру
public class GenreModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

// модель для створення жанру — без Id
public class CreateGenreModel
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
