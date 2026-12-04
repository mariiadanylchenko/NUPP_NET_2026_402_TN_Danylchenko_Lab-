namespace Library.Infrastructure.Models;

// один-до-одного: бібліотечний квиток ↔ читач
public class LibraryCardModel
{
    public int Id { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public DateTime IssuedDate { get; set; }

    // зовнішній ключ до читача
    public int ReaderId { get; set; }
    public ReaderModel Reader { get; set; } = null!;
}
