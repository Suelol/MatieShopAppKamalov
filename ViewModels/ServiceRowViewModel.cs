using System;
using System.Globalization;
using System.IO;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using MatieShopApp.Data;

namespace MatieShopApp.ViewModels;

public sealed class ServiceRowViewModel
{
    private static readonly CultureInfo ruCulture = CultureInfo.GetCultureInfo("ru-RU");

    public ServiceRowViewModel(Service service, string resourcesDirectory)
    {
        ServiceId = service.Id;
        Title = service.Name;
        DescriptionLine = string.IsNullOrWhiteSpace(service.Description)
            ? "—"
            : service.Description.Trim();

        var updated = service.Lastmodified ?? service.Createdat ?? DateTime.Now;
        UpdatedLine = "Обновлено: " + updated.ToString("dd.MM.yyyy HH:mm", ruCulture);

        var priceStr = service.Price.ToString("N2", ruCulture);
        PriceLine = "Цена: " + priceStr + " ₽";

        PhotoPath = resolvePhotoPath(service.Id, resourcesDirectory);
        Thumbnail = tryLoadThumbnail(PhotoPath);
    }

    public int ServiceId { get; }

    public string Title { get; }

    public string DescriptionLine { get; }

    public string UpdatedLine { get; }

    public string PriceLine { get; }

    public string? PhotoPath { get; }

    public IImage? Thumbnail { get; }

    public bool HasPhoto => Thumbnail != null;

    public bool ShowPlaceholder => Thumbnail == null;

    private static string? resolvePhotoPath(int id, string resourcesDirectory)
    {
        if (!Directory.Exists(resourcesDirectory))
            return null;

        foreach (var ext in new[] { ".png", ".jpg", ".jpeg", ".webp" })
        {
            var path = Path.Combine(resourcesDirectory, id + ext);
            if (File.Exists(path))
                return path;
        }

        return null;
    }

    private static IImage? tryLoadThumbnail(string? path)
    {
        if (string.IsNullOrEmpty(path) || !File.Exists(path))
            return null;
        try
        {
            return new Bitmap(path);
        }
        catch
        {
            return null;
        }
    }
}
