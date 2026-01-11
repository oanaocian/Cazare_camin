using Cazare_camin.Mobile.Services;
using Cazare_camin.Shared.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Cazare_camin.Mobile.ViewModels
{
    public partial class PlatiViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;

        [ObservableProperty]
        private ObservableCollection<Plata> _plati = new();

        public PlatiViewModel(ApiService apiService)
        {
            _apiService = apiService;
            Title = "Plăți";
        }

        [RelayCommand]
        public async Task LoadPlatiAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                var list = await _apiService.GetPlatiAsync();
                Plati.Clear();
                foreach (var item in list)
                {
                    Plati.Add(item);
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task GoToDetailAsync(Plata? plata)
        {
            if (plata == null) return;
            await Shell.Current.GoToAsync($"plataDetail?id={plata.PlataId}");
        }

        [RelayCommand]
        private async Task AddPlataAsync()
        {
            await Shell.Current.GoToAsync("plataDetail?id=0");
        }

        [RelayCommand]
        private async Task DeletePlataAsync(Plata plata)
        {
            var confirm = await Shell.Current.DisplayAlert("Confirmare",
                $"Șterge plata de {plata.Suma} RON?", "Da", "Nu");

            if (confirm)
            {
                var result = await _apiService.DeletePlataAsync(plata.PlataId);
                if (result)
                {
                    Plati.Remove(plata);
                }
            }
        }
    }

    [QueryProperty(nameof(PlataId), "id")]
    public partial class PlataDetailViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;

        [ObservableProperty]
        private int _plataId = -1;

        [ObservableProperty]
        private int _alocareId;

        [ObservableProperty]
        private DateTime _dataPlata = DateTime.Today;

        [ObservableProperty]
        private decimal _suma;

        [ObservableProperty]
        private MetodaPlata _metoda = MetodaPlata.Cash;

        [ObservableProperty]
        private string? _luna;

        [ObservableProperty]
        private ObservableCollection<Alocare> _alocari = new();

        [ObservableProperty]
        private Alocare? _selectedAlocare;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        public List<MetodaPlata> MetodePlata => Enum.GetValues<MetodaPlata>().ToList();

        public PlataDetailViewModel(ApiService apiService)
        {
            _apiService = apiService;
            Title = "Plată";
        }

        partial void OnPlataIdChanged(int value)
        {
            LoadDataCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadDataAsync()
        {
            try
            {
                IsBusy = true;

                var alocariList = await _apiService.GetAlocariAsync();
                Alocari.Clear();
                foreach (var a in alocariList) Alocari.Add(a);

                if (PlataId > 0)
                {
                    var plata = await _apiService.GetPlataAsync(PlataId);
                    if (plata != null)
                    {
                        AlocareId = plata.AlocareId;
                        DataPlata = plata.DataPlata;
                        Suma = plata.Suma;
                        Metoda = plata.Metoda;
                        Luna = plata.Luna;
                        SelectedAlocare = Alocari.FirstOrDefault(a => a.AlocareId == AlocareId);
                    }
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

            if (SelectedAlocare == null)
            {
                ErrorMessage = "Selectează o alocare.";
                return;
            }
            if (Suma <= 0)
            {
                ErrorMessage = "Suma trebuie să fie mai mare decât 0.";
                return;
            }

            var plata = new Plata
            {
                PlataId = PlataId,
                AlocareId = SelectedAlocare.AlocareId,
                DataPlata = DataPlata,
                Suma = Suma,
                Metoda = Metoda,
                Luna = Luna
            };

            try
            {
                IsBusy = true;
                bool success;

                if (PlataId > 0)
                {
                    success = await _apiService.UpdatePlataAsync(plata);
                }
                else
                {
                    var created = await _apiService.CreatePlataAsync(plata);
                    success = created != null;
                }

                if (success)
                {
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    ErrorMessage = "Nu s-a putut salva plata.";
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
