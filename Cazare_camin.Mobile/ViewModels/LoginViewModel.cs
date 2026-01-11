using Cazare_camin.Mobile.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Cazare_camin.Mobile.ViewModels
{
    public partial class LoginViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;

        [ObservableProperty]
        private string _email = string.Empty;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        [ObservableProperty]
        private bool _isRegisterMode;

        [ObservableProperty]
        private string _confirmPassword = string.Empty;

        public LoginViewModel(ApiService apiService)
        {
            _apiService = apiService;
            Title = "Autentificare";
        }

        [RelayCommand]
        private async Task LoginAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                ErrorMessage = string.Empty;

                if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMessage = "Completează email și parola.";
                    return;
                }

                var result = await _apiService.LoginAsync(Email, Password);
                
                if (result.Success)
                {
                    // Save token
                    await SecureStorage.SetAsync("auth_token", result.Token ?? "");
                    await SecureStorage.SetAsync("user_role", result.Role ?? "");
                    
                    // Navigate to main page (studenti is the first route in AppShell)
                    await Shell.Current.GoToAsync("//studenti");
                }
                else
                {
                    ErrorMessage = result.Message ?? "Autentificare eșuată.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Eroare: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task RegisterAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                ErrorMessage = string.Empty;

                if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMessage = "Completează email și parola.";
                    return;
                }

                if (Password != ConfirmPassword)
                {
                    ErrorMessage = "Parolele nu coincid.";
                    return;
                }

                var result = await _apiService.RegisterAsync(Email, Password, ConfirmPassword);
                
                if (result.Success)
                {
                    await SecureStorage.SetAsync("auth_token", result.Token ?? "");
                    await SecureStorage.SetAsync("user_role", result.Role ?? "");
                    await Shell.Current.GoToAsync("//studenti");
                }
                else
                {
                    ErrorMessage = result.Message ?? "Înregistrare eșuată.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Eroare: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void ToggleMode()
        {
            IsRegisterMode = !IsRegisterMode;
            Title = IsRegisterMode ? "Înregistrare" : "Autentificare";
            ErrorMessage = string.Empty;
        }
    }
}
