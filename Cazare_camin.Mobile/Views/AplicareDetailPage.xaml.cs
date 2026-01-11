using Cazare_camin.Mobile.ViewModels;

namespace Cazare_camin.Mobile.Views;

public partial class AplicareDetailPage : ContentPage
{
    public AplicareDetailPage(AplicareDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
