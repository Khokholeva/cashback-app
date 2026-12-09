using cashback_maui;
using cashback_maui.Views.Listings;
using cashback_maui.Views.Listings.BankCardListing;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace cashback_maui.Views;

public partial class CategoryPickerViewModel : ObservableObject
{
    private readonly IEnumerable<string> _allCategories;

    private readonly Action<string?> CloseModalWithResult;

    // Список отфильтрованных подсказок
    public readonly ObservableRangeCollection<string> Suggestions = new();

    // Текст, который ввел пользователь
    [ObservableProperty]
    private string searchText;

    [ObservableProperty]
    // При изменении этого свойства автоматически обновится кнопка "Выбрать"
    [NotifyPropertyChangedFor(nameof(IsSelectEnabled))]
    private string? selectedCategory;

    // Кнопка активна только если выбран не null
    public bool IsSelectEnabled => !string.IsNullOrWhiteSpace(SelectedCategory);

    public CategoryPickerViewModel(BankCardListViewModel viewModel)
    {
        _allCategories = viewModel.MCCsIdsToNames.Values;
        UpdateSuggestions();
    }

    // Срабатывает при каждом вводе символа
    partial void OnSearchTextChanged(string value)
    {
        UpdateSuggestions();
    }

    private void UpdateSuggestions()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            Suggestions.ReplaceRange(_allCategories);
            return;
        }

        // 1. Ищем совпадения в справочнике
        var filtered = _allCategories
            .Where(c => c.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
            .ToList();

        Suggestions.ReplaceRange(filtered);
    }

    // Команда для создания новой категории (вызывается при клике на "+ Добавить...")
    [RelayCommand]
    private async Task CreateCategory()
    {
        // Пользователь сам ввел значение, его не было в списке
        var customCategory = SearchText.Trim();

        // TODO: Опционально — сохранить эту категорию в БД, чтобы она появилась в следующий раз

        CloseModalWithResult?.Invoke(customCategory);
    }

    [RelayCommand]
    private async Task ConfirmSelection()
    {
        if (string.IsNullOrEmpty(SelectedCategory)) return;

        // Закрываем окно и возвращаем выбранное значение (логика закрытия будет в Code-Behind)
        CloseModalWithResult?.Invoke(SelectedCategory);
    }

    [RelayCommand]
    private void Cancel()
    {
        CloseModalWithResult?.Invoke(null);
    }
}