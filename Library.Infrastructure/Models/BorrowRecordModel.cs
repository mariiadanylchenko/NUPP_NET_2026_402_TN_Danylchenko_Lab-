namespace Library.Infrastructure.Models;

// таблиця-місток для зв'язку багато-до-багатьох: читач ↔ книга
public class BorrowRecordModel
{
    public int Id { get; set; }

    // зовнішній ключ до книги
    public int BookId { get; set; }
    public BookModel Book { get; set; } = null!;

    // зовнішній ключ до читача
    public int ReaderId { get; set; }
    public ReaderModel Reader { get; set; } = null!;

    public DateTime BorrowedDate { get; set; }

    // null якщо книга ще не повернута
    public DateTime? ReturnedDate { get; set; }
}
