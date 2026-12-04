namespace Library.Infrastructure.Models;

// інтерфейс для сутностей з Guid-ідентифікатором (сумісність з доменним шаром)
public interface IHasGuid
{
    Guid GuidId { get; set; }
}
