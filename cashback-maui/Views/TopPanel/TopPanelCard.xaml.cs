using cashback_maui.Extensions;
using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;

namespace cashback_maui.Views.TopPanel;

public partial class TopPanelCard : ContentView
{
    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(
            nameof(Title),
            typeof(string),
            typeof(TopPanelCard),
            string.Empty);

    public static readonly BindableProperty EditActionProperty =
        BindableProperty.Create(
            nameof(EditAction),
            typeof(Action),
            typeof(TopPanelCard),
            null,
            propertyChanged: OnMenuActionsChanged);

    public static readonly BindableProperty DeleteActionProperty =
        BindableProperty.Create(
            nameof(DeleteAction),
            typeof(Action),
            typeof(TopPanelCard),
            null,
            propertyChanged: OnMenuActionsChanged);

    private bool _isMenuOpen;
    private readonly Func<Action?, Action?, TopPanelMenuPopup> CreateTopPanelMenuPopup;

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public Action? EditAction
    {
        get => (Action?)GetValue(EditActionProperty);
        set => SetValue(EditActionProperty, value);
    }

    public Action? DeleteAction
    {
        get => (Action?)GetValue(DeleteActionProperty);
        set => SetValue(DeleteActionProperty, value);
    }

    public event EventHandler? BackButtonClicked;
    public event EventHandler? MenuButtonClicked;

    public TopPanelCard(Func<Action?, Action?, TopPanelMenuPopup> createTopPanelMenuPopup)
    {
        InitializeComponent();
        UpdateMenuButtonVisibility();
        CreateTopPanelMenuPopup = createTopPanelMenuPopup;
    }

    private static void OnMenuActionsChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is TopPanelCard topPanel)
            topPanel.UpdateMenuButtonVisibility();
    }

    private void UpdateMenuButtonVisibility()
    {
        three_points_button.IsVisible =
            EditAction != null || DeleteAction != null;
    }

    private void OnBackClicked(object sender, EventArgs e)
    {
        BackButtonClicked?.Invoke(this, e);
    }

    private async void OnMenuClicked(object sender, EventArgs e)
    {
        if (_isMenuOpen)
            return;

        _isMenuOpen = true;

        if (EditAction == null && DeleteAction == null)
            return;

        var parentPage = Parent.FindParent<Page>();
        if (parentPage == null) return;

        try
        {
            var popup = CreateTopPanelMenuPopup(
                EditAction,
                DeleteAction);

            await parentPage.ShowPopupAsync(
                popup,
                new PopupOptions
                {
                    PageOverlayColor = Colors.Transparent,
                    CanBeDismissedByTappingOutsideOfPopup = true
                });
        }
        finally
        {
            _isMenuOpen = false;
        }
    }
}