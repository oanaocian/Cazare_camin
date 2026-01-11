using Cazare_camin.Mobile.Services;
using Cazare_camin.Shared.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Cazare_camin.Mobile.ViewModels
{
    public partial class CamereViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;

        [ObservableProperty]
        private ObservableCollection<Camera> _camere = new();

        public CamereViewModel(ApiService apiService)
        {
            _apiService = apiService;
            Title = "Camere";
        }

        [RelayCommand]
        public async Task LoadCamereAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                var list = await _apiService.GetCamereAsync();
                Camere.Clear();
                foreach (var item in list)
                {
                    Camere.Add(item);
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task GoToDetailAsync(Camera? camera)
        {
            if (camera == null) return;
            await Shell.Current.GoToAsync($"cameraDetail?id={camera.CameraId}");
        }

        [RelayCommand]
        private async Task AddCameraAsync()
        {
            await Shell.Current.GoToAsync("cameraDetail?id=0");
        }

        [RelayCommand]
        private async Task DeleteCameraAsync(Camera camera)
        {
            var confirm = await Shell.Current.DisplayAlert("Confirmare",
                $"Șterge camera {camera.NumarCamera}?", "Da", "Nu");

            if (confirm)
            {
                var result = await _apiService.DeleteCameraAsync(camera.CameraId);
                if (result)
                {
                    Camere.Remove(camera);
                }
            }
        }
    }

    [QueryProperty(nameof(CameraId), "id")]
    public partial class CameraDetailViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;

        [ObservableProperty]
        private int _cameraId = -1;

        [ObservableProperty]
        private int _caminId;

        [ObservableProperty]
        private string _numarCamera = string.Empty;

        [ObservableProperty]
        private int _etaj;

        [ObservableProperty]
        private int _capacitate = 1;

        [ObservableProperty]
        private ObservableCollection<Camin> _camine = new();

        [ObservableProperty]
        private Camin? _selectedCamin;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        public CameraDetailViewModel(ApiService apiService)
        {
            _apiService = apiService;
            Title = "Cameră";
        }

        partial void OnCameraIdChanged(int value)
        {
            LoadDataCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadDataAsync()
        {
            try
            {
                IsBusy = true;
                
                // Load camine for picker
                var camineList = await _apiService.GetCamineAsync();
                Camine.Clear();
                foreach (var c in camineList)
                {
                    Camine.Add(c);
                }

                if (CameraId > 0)
                {
                    var camera = await _apiService.GetCameraAsync(CameraId);
                    if (camera != null)
                    {
                        CaminId = camera.CaminId;
                        NumarCamera = camera.NumarCamera;
                        Etaj = camera.Etaj;
                        Capacitate = camera.Capacitate;
                        SelectedCamin = Camine.FirstOrDefault(c => c.CaminId == CaminId);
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

            if (SelectedCamin == null)
            {
                ErrorMessage = "Selectează un cămin.";
                return;
            }
            if (string.IsNullOrWhiteSpace(NumarCamera))
            {
                ErrorMessage = "Numărul camerei este obligatoriu.";
                return;
            }
            if (Capacitate < 1 || Capacitate > 8)
            {
                ErrorMessage = "Capacitatea trebuie să fie între 1 și 8.";
                return;
            }

            var camera = new Camera
            {
                CameraId = CameraId,
                CaminId = SelectedCamin.CaminId,
                NumarCamera = NumarCamera,
                Etaj = Etaj,
                Capacitate = Capacitate
            };

            try
            {
                IsBusy = true;
                bool success;

                if (CameraId > 0)
                {
                    success = await _apiService.UpdateCameraAsync(camera);
                }
                else
                {
                    var created = await _apiService.CreateCameraAsync(camera);
                    success = created != null;
                }

                if (success)
                {
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    ErrorMessage = "Nu s-a putut salva camera.";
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
