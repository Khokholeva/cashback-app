
using cashback_domain.Entities;
using cashback_maui.Navigation;

namespace cashback_maui.Views;

public partial class CashbacksView : ContentView
{
    private IBankCardLocalRepository localRepository;

    public CashbacksView(IBankCardLocalRepository localRepository)
    {
        InitializeComponent();
        this.localRepository = localRepository;
    }
}
