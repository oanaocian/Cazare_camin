using CommunityToolkit.Mvvm.Input;

namespace Cazare_camin.Mobile.ViewModels
{
    public partial class HomeViewModel : BaseViewModel
    {
        public HomeViewModel()
        {
            Title = "Acasă";
        }

        [RelayCommand]
        private async Task GoToStudentiAsync() => await Shell.Current.GoToAsync("//studenti");

        [RelayCommand]
        private async Task GoToCamineAsync() => await Shell.Current.GoToAsync("//camine");

        [RelayCommand]
        private async Task GoToCamereAsync() => await Shell.Current.GoToAsync("//camere");

        [RelayCommand]
        private async Task GoToAplicariAsync() => await Shell.Current.GoToAsync("//aplicari");

        [RelayCommand]
        private async Task GoToAlocariAsync() => await Shell.Current.GoToAsync("//alocari");

        [RelayCommand]
        private async Task GoToPlatiAsync() => await Shell.Current.GoToAsync("//plati");

        [RelayCommand]
        private async Task LogoutAsync()
        {
            RemoveToken();
            await Shell.Current.GoToAsync("//login");
        }

        [RelayCommand]
        private async Task GoToLoginAsync()
        {
             // Force navigation to login page (even if already there, though unlikely from Home)
             await Shell.Current.GoToAsync("//login");
        }

        [RelayCommand]
        private async Task GoToRegisterAsync()
        {
            // Navigate to login but we might want to trigger register mode. 
            // For now, simpliest is to go to login page where register link exists.
            await Shell.Current.GoToAsync("//login");
        }

        private void RemoveToken()
        {
            try
            {
                SecureStorage.Remove("auth_token");
                // Reset api service token if accessible, but HomeViewModel doesn't have ApiService injected yet.
                // We should inject ApiService to clear it properly.
            }
            catch { }
        }
    }
}
