using Cazare_camin.Mobile.Services;
using Cazare_camin.Shared.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Cazare_camin.Mobile.ViewModels
{
    public partial class CamineViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;

        [ObservableProperty]
        private ObservableCollection<Camin> _camine = new();

        public CamineViewModel(ApiService apiService)
        {
            _apiService = apiService;
            Title = "Cămine";
        }

        [RelayCommand]
        public async Task LoadCamineAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                var list = await _apiService.GetCamineAsync();
                Camine.Clear();
                foreach (var item in list)
                {
                    Camine.Add(item);
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task GoToDetailAsync(Camin? camin)
        {
            if (camin == null) return;
            await Shell.Current.GoToAsync($"caminDetail?id={camin.CaminId}");
        }

        [RelayCommand]
        private async Task AddCaminAsync()
        {
            await Shell.Current.GoToAsync("caminDetail?id=0");
        }

        [RelayCommand]
        private async Task DeleteCaminAsync(Camin camin)
        {
            var confirm = await Shell.Current.DisplayAlert("Confirmare",
                $"Șterge căminul {camin.NumeCamin}?", "Da", "Nu");

            if (confirm)
            {
                var result = await _apiService.DeleteCaminAsync(camin.CaminId);
                if (result)
                {
                    Camine.Remove(camin);
                }
            }
        }
    }

    [QueryProperty(nameof(CaminId), "id")]
    public partial class CaminDetailViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;

        [ObservableProperty]
        private int _caminId;

        [ObservableProperty]
        private string _numeCamin = string.Empty;

        [ObservableProperty]
        private string _adresa = string.Empty;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        public CaminDetailViewModel(ApiService apiService)
        {
            _apiService = apiService;
            Title = "Cămin";
        }

        partial void OnCaminIdChanged(int value)
        {
            if (value > 0) LoadCaminCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadCaminAsync()
        {
            if (CaminId <= 0) return;

            try
            {
                IsBusy = true;
                var camin = await _apiService.GetCaminAsync(CaminId);
                if (camin != null)
                {
                    NumeCamin = camin.NumeCamin;
                    Adresa = camin.Adresa;
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(NumeCamin))
            {
                ErrorMessage = "Numele căminului este obligatoriu.";
                return;
            }
            if (string.IsNullOrWhiteSpace(Adresa))
            {
                ErrorMessage = "Adresa este obligatorie.";
                return;
            }

            var camin = new Camin
            {
                CaminId = CaminId,
                NumeCamin = NumeCamin,
                Adresa = Adresa
            };

            try
            {
                IsBusy = true;
                bool success;

                if (CaminId > 0)
                {
                    success = await _apiService.UpdateCaminAsync(camin);
                }
                else
                {
                    var created = await _apiService.CreateCaminAsync(camin);
                    success = created != null;
                }

                if (success)
                {
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    ErrorMessage = "Nu s-a putut salva căminul.";
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task CancelAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
