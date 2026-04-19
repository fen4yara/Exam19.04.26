namespace Exam.Services;

/// <summary>Параметры списка услуг (вкладки макета + поиск + коллекция).</summary>
public readonly record struct ServiceQuery(
    int TabIndex,
    string? SearchNeedle,
    string? CollectionNameExact);
