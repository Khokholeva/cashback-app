namespace cashback_maui.Views.TopPanel;

public partial class TopPanelRoot : ContentView
{
	public EventHandler? OnPlusButtonClicked;
	public EventHandler<TextChangedEventArgs>? OnSearchTextChanged;

	public TopPanelRoot()
	{
		InitializeComponent();
	}

    private void OnEntryTextChanged(object sender, TextChangedEventArgs e)
    {
        OnSearchTextChanged?.Invoke(this, e);
    }

    private void OnPlusButtonTapped(object sender, EventArgs e)
    {
        OnPlusButtonClicked?.Invoke(this, e);
    }
}