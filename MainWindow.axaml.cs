using System;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.VisualTree;
using MatieShopApp.Data;
using MatieShopApp.ViewModels;
using MatieShopApp.Views;

namespace MatieShopApp;

public partial class MainWindow : Window
{
    private bool allowClose;

    public MainWindow()
    {
        InitializeComponent();
        var resourcesDirectory = Path.Combine(AppContext.BaseDirectory, "Ресурсы");
        DataContext = new ServicesListViewModel(
            () => new AppDbContext(),
            resourcesDirectory,
            msg => _ = showErrorAsync(msg),
            openEditAsync,
            openManageCollectionsAsync);

        var baseDir = AppContext.BaseDirectory;
        var logoCandidates = new[]
        {
            Path.Combine(baseDir, "Resources", "Logo.png"),
            Path.Combine(baseDir, "Resources", "Logo.ico"),
            Path.Combine(resourcesDirectory, "logo.png"),
        };
        foreach (var logoPath in logoCandidates)
        {
            if (!File.Exists(logoPath))
                continue;
            try
            {
                logoImage.Source = new Bitmap(logoPath);
                break;
            }
            catch
            {
                // try next candidate
            }
        }

        minimizeButton.Click += (_, _) => WindowState = WindowState.Minimized;
        closeButton.Click += async (_, _) => await tryCloseAsync();
        exitButton.Click += async (_, _) => await tryCloseAsync();
        servicesNavButton.Click += async (_, _) =>
        {
            if (DataContext is ServicesListViewModel vm)
                await vm.RefreshDataAsync();
        };
        Closing += onClosing;
        Loaded += async (_, _) =>
        {
            if (DataContext is ServicesListViewModel vm)
                await vm.RefreshDataAsync();
        };
    }

    private async Task openEditAsync(int? serviceId)
    {
        var dlg = new EditServiceWindow(serviceId);
        await dlg.ShowDialog(this);
    }

    private async Task openManageCollectionsAsync()
    {
        var dlg = new ManageCollectionsWindow();
        await dlg.ShowDialog(this);
    }

    private async Task showErrorAsync(string message)
    {
        var panel = new StackPanel
        {
            Margin = new Thickness(16),
            Spacing = 12
        };
        panel.Children.Add(new TextBlock
        {
            Text = message,
            TextWrapping = TextWrapping.Wrap,
            MaxWidth = 420,
            Foreground = Brushes.Black
        });
        var ok = new Button
        {
            Content = "ОК",
            HorizontalAlignment = HorizontalAlignment.Right,
            MinWidth = 88,
            Background = Brushes.White,
            Foreground = Brushes.Black,
            BorderBrush = new SolidColorBrush(Color.Parse("#CCCCCC")),
            BorderThickness = new Thickness(1)
        };
        panel.Children.Add(ok);
        var dlg = new Window
        {
            Title = "Ошибка",
            Content = panel,
            SizeToContent = SizeToContent.WidthAndHeight,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = Brushes.White
        };
        ok.Click += (_, _) => dlg.Close();
        await dlg.ShowDialog(this);
    }

    private async void onClosing(object? sender, CancelEventArgs e)
    {
        if (allowClose)
            return;
        e.Cancel = true;
        await tryCloseAsync();
    }

    private async Task tryCloseAsync()
    {
        var panel = new StackPanel { Margin = new Thickness(16), Spacing = 12 };
        panel.Children.Add(new TextBlock
        {
            Text = "Закрыть приложение?",
            TextWrapping = TextWrapping.Wrap,
            Foreground = Brushes.Black
        });
        var row = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Spacing = 8
        };
        var yes = new Button
        {
            Content = "Да",
            MinWidth = 88,
            Background = Brushes.White,
            Foreground = Brushes.Black,
            BorderBrush = new SolidColorBrush(Color.Parse("#CCCCCC")),
            BorderThickness = new Thickness(1)
        };
        var no = new Button
        {
            Content = "Нет",
            MinWidth = 88,
            Background = Brushes.White,
            Foreground = Brushes.Black,
            BorderBrush = new SolidColorBrush(Color.Parse("#CCCCCC")),
            BorderThickness = new Thickness(1)
        };
        row.Children.Add(yes);
        row.Children.Add(no);
        panel.Children.Add(row);
        var dlg = new Window
        {
            Title = "Матье",
            Content = panel,
            SizeToContent = SizeToContent.WidthAndHeight,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = Brushes.White
        };
        bool? result = null;
        yes.Click += (_, _) =>
        {
            result = true;
            dlg.Close();
        };
        no.Click += (_, _) =>
        {
            result = false;
            dlg.Close();
        };
        await dlg.ShowDialog(this);
        if (result != true)
            return;
        allowClose = true;
        Close();
    }

    private void titleBar_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.Source is Visual v)
        {
            for (var x = v; x != null; x = x.GetVisualParent())
            {
                if (x is Button)
                    return;
            }
        }

        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            BeginMoveDrag(e);
    }

    private async void servicesList_OnDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (servicesList.SelectedItem is not ServiceRowViewModel row || DataContext is not ServicesListViewModel vm)
            return;
        await vm.editRowAsync(row);
    }

    private async void editServiceButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: ServiceRowViewModel row })
            return;
        if (DataContext is not ServicesListViewModel vm)
            return;
        await vm.editRowAsync(row);
    }

    private void sortOrderButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ServicesListViewModel vm)
            vm.ToggleSortOrder();
    }

    private async void addServiceButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ServicesListViewModel vm)
            await vm.AddNewServiceAsync();
    }

    private async void manageCollectionsButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ServicesListViewModel vm)
            await vm.OpenCollectionsManagementAsync();
    }

    private async void prevPageButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ServicesListViewModel vm)
            await vm.GoToPreviousPageAsync();
    }

    private async void nextPageButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ServicesListViewModel vm)
            await vm.GoToNextPageAsync();
    }
}
