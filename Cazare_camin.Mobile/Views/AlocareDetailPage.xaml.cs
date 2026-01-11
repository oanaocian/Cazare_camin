using Cazare_camin.Mobile.ViewModels;

namespace Cazare_camin.Mobile.Views;

public partial class AlocareDetailPage : ContentPage
{
    public AlocareDetailPage(AlocareDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
