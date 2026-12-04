namespace Library.Infrastructure.Models;

// TPT: окрема таблиця Authors — поля специфічні для автора
public class AuthorModel : PersonModel
{
    public string Pseudonym { get; set; } = string.Empty;
    public int BirthYear { get; set; }
    public string Biography { get; set; } = string.Empty;

    // один-до-багатьох: автор → книги
    public List<BookModel> Books { get; set; } = new();
}
