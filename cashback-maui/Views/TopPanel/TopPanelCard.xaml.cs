namespace cashback_maui.Views.TopPanel;

public partial class TopPanelCard : ContentView
{
    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(
            nameof(Title),
            typeof(string),
            typeof(TopPanelCard),
            string.Empty);

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public event EventHandler? BackButtonClicked;

    public TopPanelCard()
    {
        InitializeComponent();
    }

    private void OnBackClicked(object sender, EventArgs e)
    {
        BackButtonClicked?.Invoke(this, e);
    }
}