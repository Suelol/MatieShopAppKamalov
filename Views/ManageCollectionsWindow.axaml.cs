using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MatieShopApp.Data;
using Microsoft.EntityFrameworkCore;

namespace MatieShopApp.Views;

public partial class ManageCollectionsWindow : Window
{
    public ManageCollectionsWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await reloadAsync();
        addButton.Click += async (_, _) => await addAsync();
        deleteButton.Click += async (_, _) => await deleteAsync();
        closeButton.Click += (_, _) => Close();
    }

    private async Task reloadAsync()
    {
        errorText.Text = string.Empty;
        await using var db = new AppDbContext();
        var list = await db.Collections.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        collectionsList.ItemsSource = list;
    }

    private async Task addAsync()
    {
        errorText.Text = string.Empty;
        var name = newNameBox.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(name))
        {
            errorText.Text = "Введите название.";
            return;
        }

        try
        {
            await using var db = new AppDbContext();
            var exists = await db.Collections.AnyAsync(c => c.Name.ToLower() == name.ToLower());
            if (exists)
            {
                errorText.Text = "Такая коллекция уже есть.";
                return;
            }

            db.Collections.Add(new Collection { Name = name });
            await db.SaveChangesAsync();
            newNameBox.Text = string.Empty;
            await reloadAsync();
        }
        catch (Exception ex)
        {
            errorText.Text = ex.Message;
        }
    }

    private async Task deleteAsync()
    {
        errorText.Text = string.Empty;
        if (collectionsList.SelectedItem is not Collection selected)
        {
            errorText.Text = "Выберите коллекцию в списке.";
            return;
        }

        try
        {
            await using var db = new AppDbContext();
            var entity = await db.Collections.FirstOrDefaultAsync(c => c.Id == selected.Id);
            if (entity == null)
            {
                await reloadAsync();
                return;
            }

            var links = await db.Servicecollections
                .Where(sc => sc.Collectionid == entity.Id)
                .ToListAsync();
            db.Servicecollections.RemoveRange(links);
            db.Collections.Remove(entity);
            await db.SaveChangesAsync();
            await reloadAsync();
        }
        catch (Exception ex)
        {
            errorText.Text = ex.Message;
        }
    }
}
