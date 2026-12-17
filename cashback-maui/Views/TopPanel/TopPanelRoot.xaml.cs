namespace cashback_maui.Views.TopPanel;

public partial class TopPanelRoot : ContentView
{
    public EventHandler? OnPlusButtonClicked;
    public EventHandler<TextChangedEventArgs>? OnSearchTextChanged;

    public TopPanelRoot()
    {
        InitializeComponent();
    }

    private async void OnProfileTapped(object sender, TappedEventArgs e)
    {
        await ShowNotImplementedMessageAsync();
    }

    private void OnEntryTextChanged(object sender, TextChangedEventArgs e)
    {
        OnSearchTextChanged?.Invoke(this, e);
    }

    private void OnPlusButtonTapped(object sender, EventArgs e)
    {
        OnPlusButtonClicked?.Invoke(this, e);
    }

    private async Task ShowNotImplementedMessageAsync()
    {
        if (Application.Current?.Windows.FirstOrDefault() is not null)
        {
            await Application.Current.Windows.FirstOrDefault()!.Page!.DisplayAlertAsync(
                "Внимание",
                "Этот функционал пока не реализован",
                "OK");
        }
    }
}