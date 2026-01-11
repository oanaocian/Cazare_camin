using Cazare_camin.Mobile.Services;

namespace Cazare_camin.Mobile;

public partial class App : Application
{
    private readonly ApiService _apiService;

    public App(ApiService apiService)
    {
        InitializeComponent();
        _apiService = apiService;
        
        // Restore saved token if exists
        RestoreTokenAsync();
        
        MainPage = new AppShell();
    }

    private async void RestoreTokenAsync()
    {
        try
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (!string.IsNullOrEmpty(token))
            {
                _apiService.SetToken(token);
                await Shell.Current.GoToAsync("//home");
            }
        }
        catch
        {
            // Ignore errors during token restoration
        }
    }
}
