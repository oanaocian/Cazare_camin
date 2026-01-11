using Cazare_camin.Mobile.ViewModels;

namespace Cazare_camin.Mobile.Views;

public partial class CameraDetailPage : ContentPage
{
    public CameraDetailPage(CameraDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
