using Cazare_camin.Mobile.ViewModels;

namespace Cazare_camin.Mobile.Views;

public partial class CaminDetailPage : ContentPage
{
    public CaminDetailPage(CaminDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
