using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MatieShopApp.Data;
using Microsoft.EntityFrameworkCore;

namespace MatieShopApp.ViewModels;

public partial class ServicesListViewModel : ObservableObject
{
    private readonly Func<AppDbContext> createDbContext;
    private readonly string resourcesDirectory;
    private readonly Action<string> showError;
    private readonly Func<int?, Task> openEditAsync;
    private readonly Func<Task>? openManageCollectionsAsync;
    private bool suppressCollectionSelectionRefresh;

    public ServicesListViewModel(
        Func<AppDbContext> createDbContext,
        string resourcesDirectory,
        Action<string> showError,
        Func<int?, Task> openEditAsync,
        Func<Task>? openManageCollectionsAsync = null)
    {
        this.createDbContext = createDbContext;
        this.resourcesDirectory = resourcesDirectory;
        this.showError = showError;
        this.openEditAsync = openEditAsync;
        this.openManageCollectionsAsync = openManageCollectionsAsync;
    }

    public string SortModeCaption => SortDescending ? "Сортировка Я–А" : "Сортировка А–Я";

    public bool IsCustomTabActive => DirectionTabIndex == 0;

    public bool IsCosplayTabActive => DirectionTabIndex == 1;

    public string RangeCountPart => TotalCount == 0 ? "0" : $"{DisplayFrom}-{DisplayTo}";

    public string RangeTotalPart => $" из {TotalCount}";

    [ObservableProperty]
    private int directionTabIndex;

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private CollectionOptionViewModel? selectedCollectionOption;

    [ObservableProperty]
    private bool sortDescending;

    [ObservableProperty]
    private int currentPage = 1;

    [ObservableProperty]
    private int pageSize = 3;

    [ObservableProperty]
    private int totalCount;

    [ObservableProperty]
    private string rangeLabel = "0 из 0";

    [ObservableProperty]
    private ObservableCollection<CollectionOptionViewModel> collectionOptions = new();

    [ObservableProperty]
    private ObservableCollection<ServiceRowViewModel> items = new();

    public int PageCount => TotalCount <= 0 ? 1 : (int)Math.Ceiling(TotalCount / (double)PageSize);

    public int DisplayFrom => TotalCount == 0 ? 0 : (CurrentPage - 1) * PageSize + 1;

    public int DisplayTo => TotalCount == 0 ? 0 : Math.Min(CurrentPage * PageSize, TotalCount);

    partial void OnDirectionTabIndexChanged(int value)
    {
        OnPropertyChanged(nameof(IsCustomTabActive));
        OnPropertyChanged(nameof(IsCosplayTabActive));
        CurrentPage = 1;
        _ = refreshAsync();
    }

    partial void OnSearchTextChanged(string value)
    {
        CurrentPage = 1;
        _ = refreshAsync();
    }

    partial void OnSelectedCollectionOptionChanged(CollectionOptionViewModel? value)
    {
        if (suppressCollectionSelectionRefresh)
            return;
        CurrentPage = 1;
        _ = refreshAsync();
    }

    partial void OnSortDescendingChanged(bool value)
    {
        CurrentPage = 1;
        OnPropertyChanged(nameof(SortModeCaption));
        _ = refreshAsync();
    }

    [RelayCommand]
    private void toggleSort()
    {
        SortDescending = !SortDescending;
    }

    [RelayCommand]
    private void setDirectionTab(object? parameter)
    {
        var idx = 0;
        switch (parameter)
        {
            case int i:
                idx = i;
                break;
            case long l:
                idx = (int)l;
                break;
            default:
                if (parameter != null && int.TryParse(parameter.ToString(), out var p))
                    idx = p;
                break;
        }

        if (idx < 0)
            idx = 0;
        if (idx > 1)
            idx = 1;
        DirectionTabIndex = idx;
    }

    [RelayCommand]
    private async Task manageCollectionsAsync()
    {
        if (openManageCollectionsAsync == null)
            return;
        await openManageCollectionsAsync();
        await refreshAsync();
    }

    public Task RefreshDataAsync() => refreshAsync();

    public void ToggleSortOrder()
    {
        SortDescending = !SortDescending;
    }

    public async Task AddNewServiceAsync()
    {
        await openEditAsync(null);
        await refreshAsync();
    }

    public async Task OpenCollectionsManagementAsync()
    {
        if (openManageCollectionsAsync != null)
            await openManageCollectionsAsync();
        await refreshAsync();
    }

    public async Task GoToPreviousPageAsync()
    {
        if (CurrentPage > 1)
            CurrentPage--;
        await refreshAsync();
    }

    public async Task GoToNextPageAsync()
    {
        if (CurrentPage < PageCount)
            CurrentPage++;
        await refreshAsync();
    }

    [RelayCommand]
    private async Task refreshAsync()
    {
        try
        {
            await using var db = createDbContext();
            await loadCollectionOptionsAsync(db);
            var query = buildBaseQuery(db);
            var list = await query.ToListAsync();
            TotalCount = list.Count;
            if (CurrentPage > PageCount && PageCount > 0)
                CurrentPage = PageCount;
            if (CurrentPage < 1)
                CurrentPage = 1;

            var pageItems = list
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            Items.Clear();
            foreach (var s in pageItems)
                Items.Add(new ServiceRowViewModel(s, resourcesDirectory));

            RangeLabel = TotalCount == 0
                ? "0 из 0"
                : $"{DisplayFrom}-{DisplayTo} из {TotalCount}";
            OnPropertyChanged(nameof(RangeCountPart));
            OnPropertyChanged(nameof(RangeTotalPart));
        }
        catch (Exception ex)
        {
            showError(ex.Message);
        }
    }

    [RelayCommand]
    private async Task firstPageAsync()
    {
        CurrentPage = 1;
        await refreshAsync();
    }

    [RelayCommand]
    private async Task prevPageAsync()
    {
        if (CurrentPage > 1)
            CurrentPage--;
        await refreshAsync();
    }

    [RelayCommand]
    private async Task nextPageAsync()
    {
        if (CurrentPage < PageCount)
            CurrentPage++;
        await refreshAsync();
    }

    [RelayCommand]
    private async Task lastPageAsync()
    {
        CurrentPage = PageCount;
        await refreshAsync();
    }

    [RelayCommand]
    private async Task addAsync()
    {
        await openEditAsync(null);
        await refreshAsync();
    }

    [RelayCommand]
    private async Task editAsync(ServiceRowViewModel? row)
    {
        if (row == null)
            return;
        await openEditAsync(row.ServiceId);
        await refreshAsync();
    }

    public async Task editRowAsync(ServiceRowViewModel row)
    {
        await openEditAsync(row.ServiceId);
        await refreshAsync();
    }

    private async Task loadCollectionOptionsAsync(AppDbContext db)
    {
        var previousId = SelectedCollectionOption?.Id;
        var cols = await db.Collections.AsNoTracking().OrderBy(c => c.Name).ToListAsync();

        suppressCollectionSelectionRefresh = true;
        try
        {
            CollectionOptions.Clear();
            CollectionOptions.Add(new CollectionOptionViewModel(null, "Все"));
            foreach (var c in cols)
                CollectionOptions.Add(new CollectionOptionViewModel(c.Id, c.Name));

            if (CollectionOptions.Count == 0)
                return;

            SelectedCollectionOption = previousId.HasValue
                ? CollectionOptions.FirstOrDefault(o => o.Id == previousId) ?? CollectionOptions[0]
                : CollectionOptions[0];
        }
        finally
        {
            suppressCollectionSelectionRefresh = false;
        }
    }

    private IQueryable<Service> buildBaseQuery(AppDbContext db)
    {
        var services = db.Services
            .AsNoTracking()
            .Include(s => s.Servicecollections).ThenInclude(sc => sc.Collection)
            .Include(s => s.Servicemasters).ThenInclude(sm => sm.Master!).ThenInclude(m => m.User)
            .AsQueryable();

        var allCollections = db.Collections.AsNoTracking().Select(c => c.Name).ToList();
        var hasCustomMarker = allCollections.Any(ServiceDirectionFilter.IsCustomCollectionName);
        var hasCosplayMarker = allCollections.Any(ServiceDirectionFilter.IsCosplayCollectionName);

        if (DirectionTabIndex == 0 && hasCustomMarker)
        {
            var customNames = allCollections
                .Where(ServiceDirectionFilter.IsCustomCollectionName)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            services = services.Where(s => s.Servicecollections.Any(sc =>
                customNames.Contains(sc.Collection.Name)));
        }
        else if (DirectionTabIndex == 1 && hasCosplayMarker)
        {
            var cosplayNames = allCollections
                .Where(ServiceDirectionFilter.IsCosplayCollectionName)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            services = services.Where(s => s.Servicecollections.Any(sc =>
                cosplayNames.Contains(sc.Collection.Name)));
        }

        if (SelectedCollectionOption?.Id is int collectionId)
            services = services.Where(s => s.Servicecollections.Any(sc => sc.Collectionid == collectionId));

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var term = SearchText.Trim();
            services = services.Where(s => EF.Functions.ILike(s.Name, "%" + term + "%"));
        }

        services = SortDescending
            ? services.OrderByDescending(s => s.Name)
            : services.OrderBy(s => s.Name);

        return services;
    }
}

public sealed class CollectionOptionViewModel
{
    public CollectionOptionViewModel(int? id, string label)
    {
        Id = id;
        Label = label;
    }

    public int? Id { get; }
    public string Label { get; }
}
