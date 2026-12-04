namespace Library.REST.Models;

// REST-модель книги — без навігаційних властивостей EF
public class BookModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public int PublishedYear { get; set; }
    public double Price { get; set; }
    public Guid AuthorId { get; set; }
    public Guid GenreId { get; set; }
}

// модель для створення книги — без Id (генерується сервером)
public class CreateBookModel
{
    public string Title { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public int PublishedYear { get; set; }
    public double Price { get; set; }
    public Guid AuthorId { get; set; }
    public Guid GenreId { get; set; }
}
