using Cazare_camin.Mobile.ViewModels;

namespace Cazare_camin.Mobile.Views;

public partial class PlataDetailPage : ContentPage
{
    public PlataDetailPage(PlataDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
