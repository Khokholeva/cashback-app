using cashback_maui.Views.TopPanel;

namespace cashback_maui.Views;

public partial class DiscountsView : ContentView
{
    public TopPanelRoot root;

    public DiscountsView()
    {
        root.OnPlusButtonClicked += OnPlusButtonClicked;
        InitializeComponent();
    }

    public void OnPlusButtonClicked(object sender, EventArgs e)
    {
        // Реализация...
        throw new NotImplementedException();
    }
}