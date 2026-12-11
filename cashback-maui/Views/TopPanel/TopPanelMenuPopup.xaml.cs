using CommunityToolkit.Maui.Views;

namespace cashback_maui.Views.TopPanel;

public partial class TopPanelMenuPopup : Popup
{
    private readonly Action? _onEdit;
    private readonly Action? _onDelete;

    public TopPanelMenuPopup(Action? onEdit, Action? onDelete)
    {
        InitializeComponent();

        _onEdit = onEdit;
        _onDelete = onDelete;

        EditButton.IsVisible = onEdit != null;
        DeleteButton.IsVisible = onDelete != null;

        Separator.IsVisible = onEdit != null && onDelete != null;
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        await CloseAsync();
        _onEdit?.Invoke();
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        await CloseAsync();
        _onDelete?.Invoke();
    }
}
