using Cazare_camin.Mobile.ViewModels;

namespace Cazare_camin.Mobile.Views;

public partial class StudentiPage : ContentPage
{
    private readonly StudentiViewModel _viewModel;

    public StudentiPage(StudentiViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadStudentiCommand.Execute(null);
    }
}
