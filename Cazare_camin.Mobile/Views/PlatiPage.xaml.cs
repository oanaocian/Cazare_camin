using Cazare_camin.Mobile.ViewModels;

namespace Cazare_camin.Mobile.Views;

public partial class PlatiPage : ContentPage
{
    private readonly PlatiViewModel _viewModel;

    public PlatiPage(PlatiViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadPlatiCommand.Execute(null);
    }
}
