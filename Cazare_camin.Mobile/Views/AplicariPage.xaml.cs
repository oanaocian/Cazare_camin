using Cazare_camin.Mobile.ViewModels;

namespace Cazare_camin.Mobile.Views;

public partial class AplicariPage : ContentPage
{
    private readonly AplicariViewModel _viewModel;

    public AplicariPage(AplicariViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadAplicariCommand.Execute(null);
    }
}
