namespace Exam.Models;

/// <summary>Вычисляемые поля для карточки услуги (макет Word).</summary>
public partial class ServiceListItem
{
    /// <summary>Текст как в макете: описание услуги / товара.</summary>
    public string CardInfoLine =>
        string.IsNullOrWhiteSpace(Description)
            ? $"Информация об услуге «{Name}» и коллекции «{CollectionName}»."
            : Description!;

    public string SubLine =>
        $"{Price:N0} ₽ · {DurationMinutes} мин · {CollectionName}";
}
