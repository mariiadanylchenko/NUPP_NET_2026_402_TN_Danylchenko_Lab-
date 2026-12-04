namespace Library.Infrastructure.Models;

// TPT: окрема таблиця Readers — поля специфічні для читача
public class ReaderModel : PersonModel
{
    public DateTime MembershipDate { get; set; }
    public int BorrowedBooksCount { get; set; }

    // один-до-одного: читач → бібліотечний квиток
    public LibraryCardModel? LibraryCard { get; set; }

    // багато-до-багатьох: читач ↔ книги через BorrowRecordModel
    public List<BorrowRecordModel> BorrowRecords { get; set; } = new();
}
