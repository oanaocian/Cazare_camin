using Cazare_camin.Mobile.ViewModels;

namespace Cazare_camin.Mobile.Views;

public partial class CaminePage : ContentPage
{
    private readonly CamineViewModel _viewModel;

    public CaminePage(CamineViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadCamineCommand.Execute(null);
    }
}
