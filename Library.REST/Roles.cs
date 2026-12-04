namespace Library.REST;

// ролі користувачів системи
public static class Roles
{
    public const string Reader = "Reader";               // читач — перегляд
    public const string Librarian = "Librarian";         // бібліотекар — створення/оновлення
    public const string Admin = "Admin";                 // адміністратор — повний доступ
    public const string LibrarianOrAdmin = "Librarian,Admin"; // комбінована константа для атрибутів
}
