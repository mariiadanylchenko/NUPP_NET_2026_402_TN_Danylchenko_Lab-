namespace Library.Infrastructure.Models;

// TPT: базова таблиця Persons — спільні поля для авторів і читачів
public abstract class PersonModel : IHasGuid
{
    public int Id { get; set; }

    // Guid для сумісності з доменними об'єктами Library.Common
    public Guid GuidId { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
