using Cazare_camin.Mobile.ViewModels;

namespace Cazare_camin.Mobile.Views;

public partial class CamerePage : ContentPage
{
    private readonly CamereViewModel _viewModel;

    public CamerePage(CamereViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadCamereCommand.Execute(null);
    }
}
