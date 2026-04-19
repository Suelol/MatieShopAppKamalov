namespace MatieShopApp;

/// <summary>
/// Направление «Кастом» / «Косплей» определяется по названию коллекции в БД (без отдельного поля в таблице).
/// </summary>
internal static class ServiceDirectionFilter
{
    internal static bool IsCosplayCollectionName(string name)
    {
        var n = name.Trim().ToLowerInvariant();
        return n.Contains("косплей") || n.Contains("cosplay");
    }

    internal static bool IsCustomCollectionName(string name)
    {
        var n = name.Trim().ToLowerInvariant();
        return n.Contains("кастом") || n.Contains("custom") || n.Contains("кастомизац");
    }
}
