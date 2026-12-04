namespace cashback_maui.Views.TopPanel;

public partial class TopPanelRoot : ContentView
{
	public EventHandler? OnPlusButtonClicked;
	public EventHandler<TextChangedEventArgs>? OnSearchTextChanged;

	public TopPanelRoot()
	{
		InitializeComponent();
	}
}