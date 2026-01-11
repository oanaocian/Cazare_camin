using Cazare_camin.Mobile.ViewModels;

namespace Cazare_camin.Mobile.Views;

public partial class AlocariPage : ContentPage
{
    private readonly AlocariViewModel _viewModel;

    public AlocariPage(AlocariViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadAlocariCommand.Execute(null);
    }
}
