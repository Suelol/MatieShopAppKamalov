using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using MatieShopApp.Data;
using Microsoft.EntityFrameworkCore;

namespace MatieShopApp.Views;

public partial class EditServiceWindow : Window
{
    private readonly int? serviceId;
    private readonly List<(int id, CheckBox box)> collectionChecks = new();
    private readonly List<(int id, CheckBox box)> masterChecks = new();

    public EditServiceWindow()
        : this(null)
    {
    }

    public EditServiceWindow(int? serviceId)
    {
        this.serviceId = serviceId;
        InitializeComponent();
        Title = serviceId.HasValue ? "Редактирование услуги" : "Новая услуга";
        Loaded += onLoaded;
        saveButton.Click += onSaveClick;
        cancelButton.Click += (_, _) => Close();
    }

    private async void onLoaded(object? sender, RoutedEventArgs e)
    {
        await loadAsync();
    }

    private async Task loadAsync()
    {
        await using var db = new AppDbContext();
        var collections = await db.Collections.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        collectionsPanel.Children.Clear();
        collectionChecks.Clear();
        foreach (var c in collections)
        {
            var cb = new CheckBox { Content = c.Name, Tag = c.Id, Foreground = Brushes.Black };
            collectionsPanel.Children.Add(cb);
            collectionChecks.Add((c.Id, cb));
        }

        var masters = await db.Masters
            .AsNoTracking()
            .Include(m => m.User)
            .Where(m => m.Isactive != false)
            .OrderBy(m => m.User!.Fullname)
            .ToListAsync();

        mastersPanel.Children.Clear();
        masterChecks.Clear();
        foreach (var m in masters)
        {
            var label = m.User?.Fullname ?? ("Мастер #" + m.Id);
            var cb = new CheckBox { Content = label, Tag = m.Id, Foreground = Brushes.Black };
            mastersPanel.Children.Add(cb);
            masterChecks.Add((m.Id, cb));
        }

        if (!serviceId.HasValue)
            return;

        var sid = serviceId.Value;
        var service = await db.Services
            .Include(s => s.Servicecollections)
            .Include(s => s.Servicemasters)
            .AsSplitQuery()
            .FirstOrDefaultAsync(s => s.Id == sid);

        if (service == null)
        {
            errorText.Text = "Услуга не найдена.";
            return;
        }

        nameBox.Text = service.Name;
        descriptionBox.Text = service.Description ?? string.Empty;
        priceBox.Text = service.Price.ToString(CultureInfo.CurrentCulture);
        durationBox.Text = service.Durationminutes.ToString(CultureInfo.InvariantCulture);

        var selectedCollections = service.Servicecollections.Select(sc => sc.Collectionid).ToHashSet();
        foreach (var (id, box) in collectionChecks)
            box.IsChecked = selectedCollections.Contains(id);

        var selectedMasters = service.Servicemasters.Where(sm => sm.Isactive != false).Select(sm => sm.Masterid)
            .ToHashSet();
        foreach (var (id, box) in masterChecks)
            box.IsChecked = selectedMasters.Contains(id);
    }

    private async void onSaveClick(object? sender, RoutedEventArgs e)
    {
        errorText.Text = string.Empty;
        var name = nameBox.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(name))
        {
            errorText.Text = "Укажите название.";
            return;
        }

        if (!decimal.TryParse(priceBox.Text?.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture,
                out var price) || price < 0)
        {
            errorText.Text = "Укажите корректную цену.";
            return;
        }

        if (!int.TryParse(durationBox.Text?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture,
                out var duration) || duration < 1)
        {
            errorText.Text = "Укажите длительность в минутах (целое число больше 0).";
            return;
        }

        try
        {
            await using var db = new AppDbContext();
            Service entity;
            if (serviceId.HasValue)
            {
                entity = await db.Services.FirstAsync(s => s.Id == serviceId.Value);
            }
            else
            {
                entity = new Service
                {
                    Createdat = DateTime.Now,
                    Lastmodified = DateTime.Now
                };
                db.Services.Add(entity);
                await db.SaveChangesAsync();
            }

            entity.Name = name;
            entity.Description = string.IsNullOrWhiteSpace(descriptionBox.Text) ? null : descriptionBox.Text.Trim();
            entity.Price = price;
            entity.Durationminutes = duration;
            entity.Lastmodified = DateTime.Now;

            var existingSc = await db.Servicecollections.Where(sc => sc.Serviceid == entity.Id).ToListAsync();
            db.Servicecollections.RemoveRange(existingSc);

            foreach (var (cid, cb) in collectionChecks)
            {
                if (cb.IsChecked == true)
                {
                    db.Servicecollections.Add(new Servicecollection
                    {
                        Serviceid = entity.Id,
                        Collectionid = cid
                    });
                }
            }

            var existingSm = await db.Servicemasters.Where(sm => sm.Serviceid == entity.Id).ToListAsync();
            db.Servicemasters.RemoveRange(existingSm);

            foreach (var (mid, cb) in masterChecks)
            {
                if (cb.IsChecked == true)
                {
                    db.Servicemasters.Add(new Servicemaster
                    {
                        Serviceid = entity.Id,
                        Masterid = mid,
                        Isactive = true
                    });
                }
            }

            await db.SaveChangesAsync();
            Close();
        }
        catch (Exception ex)
        {
            errorText.Text = ex.Message;
        }
    }
}
