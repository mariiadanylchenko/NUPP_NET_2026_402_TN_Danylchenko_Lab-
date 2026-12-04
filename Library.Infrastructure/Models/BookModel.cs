namespace Library.Infrastructure.Models;

// таблиця книг
public class BookModel : IHasGuid
{
    public int Id { get; set; }

    // Guid для сумісності з доменним шаром
    public Guid GuidId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public int PublishedYear { get; set; }
    public double Price { get; set; }

    // зовнішній ключ: багато книг → один автор
    public int AuthorId { get; set; }
    public AuthorModel Author { get; set; } = null!;

    // зовнішній ключ: багато книг → один жанр
    public int GenreId { get; set; }
    public GenreModel Genre { get; set; } = null!;

    // багато-до-багатьох: книга ↔ читачі через BorrowRecordModel
    public List<BorrowRecordModel> BorrowRecords { get; set; } = new();
}
