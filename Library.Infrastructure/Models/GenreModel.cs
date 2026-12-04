namespace Library.Infrastructure.Models;

// таблиця жанрів книг
public class GenreModel : IHasGuid
{
    public int Id { get; set; }

    // Guid для сумісності з доменним шаром
    public Guid GuidId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    // один-до-багатьох: жанр → книги
    public List<BookModel> Books { get; set; } = new();
}
