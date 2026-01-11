using Cazare_camin.Mobile.Services;
using Cazare_camin.Shared.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Cazare_camin.Mobile.ViewModels
{
    public partial class AlocariViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;

        [ObservableProperty]
        private ObservableCollection<Alocare> _alocari = new();

        public AlocariViewModel(ApiService apiService)
        {
            _apiService = apiService;
            Title = "Alocări";
        }

        [RelayCommand]
        public async Task LoadAlocariAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                var list = await _apiService.GetAlocariAsync();
                Alocari.Clear();
                foreach (var item in list)
                {
                    Alocari.Add(item);
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task GoToDetailAsync(Alocare? alocare)
        {
            if (alocare == null) return;
            await Shell.Current.GoToAsync($"alocareDetail?id={alocare.AlocareId}");
        }

        [RelayCommand]
        private async Task AddAlocareAsync()
        {
            await Shell.Current.GoToAsync("alocareDetail?id=0");
        }

        [RelayCommand]
        private async Task DeleteAlocareAsync(Alocare alocare)
        {
            var confirm = await Shell.Current.DisplayAlert("Confirmare",
                $"Șterge alocarea pentru {alocare.NumeStudent}?", "Da", "Nu");

            if (confirm)
            {
                var result = await _apiService.DeleteAlocareAsync(alocare.AlocareId);
                if (result)
                {
                    Alocari.Remove(alocare);
                }
            }
        }
    }

    [QueryProperty(nameof(AlocareId), "id")]
    public partial class AlocareDetailViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;

        [ObservableProperty]
        private int _alocareId = -1;

        [ObservableProperty]
        private int _aplicareId;

        [ObservableProperty]
        private int _studentId;

        [ObservableProperty]
        private int _cameraId;

        [ObservableProperty]
        private DateTime _dataAlocare = DateTime.Today;

        [ObservableProperty]
        private DateTime? _dataStart;

        [ObservableProperty]
        private DateTime? _dataSfarsit;

        [ObservableProperty]
        private string? _observatiiAdmin;

        [ObservableProperty]
        private ObservableCollection<Student> _studenti = new();

        [ObservableProperty]
        private ObservableCollection<Camera> _camere = new();

        [ObservableProperty]
        private ObservableCollection<Aplicare> _aplicari = new();

        [ObservableProperty]
        private Student? _selectedStudent;

        [ObservableProperty]
        private Camera? _selectedCamera;

        [ObservableProperty]
        private Aplicare? _selectedAplicare;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        public AlocareDetailViewModel(ApiService apiService)
        {
            _apiService = apiService;
            Title = "Alocare";
        }

        partial void OnAlocareIdChanged(int value)
        {
            LoadDataCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadDataAsync()
        {
            try
            {
                IsBusy = true;

                var studentiList = await _apiService.GetStudentiAsync();
                Studenti.Clear();
                foreach (var s in studentiList) Studenti.Add(s);

                var camereList = await _apiService.GetCamereAsync();
                Camere.Clear();
                foreach (var c in camereList) Camere.Add(c);

                var aplicariList = await _apiService.GetAplicariAsync();
                Aplicari.Clear();
                foreach (var a in aplicariList) Aplicari.Add(a);

                if (AlocareId > 0)
                {
                    var alocare = await _apiService.GetAlocareAsync(AlocareId);
                    if (alocare != null)
                    {
                        AplicareId = alocare.AplicareId;
                        StudentId = alocare.StudentId;
                        CameraId = alocare.CameraId;
                        DataAlocare = alocare.DataAlocare;
                        DataStart = alocare.DataStart;
                        DataSfarsit = alocare.DataSfarsit;
                        ObservatiiAdmin = alocare.ObservatiiAdmin;
                        SelectedStudent = Studenti.FirstOrDefault(s => s.StudentId == StudentId);
                        SelectedCamera = Camere.FirstOrDefault(c => c.CameraId == CameraId);
                        SelectedAplicare = Aplicari.FirstOrDefault(a => a.AplicareId == AplicareId);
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

            if (SelectedAplicare == null)
            {
                ErrorMessage = "Selectează o aplicare.";
                return;
            }
            if (SelectedStudent == null)
            {
                ErrorMessage = "Selectează un student.";
                return;
            }
            if (SelectedCamera == null)
            {
                ErrorMessage = "Selectează o cameră.";
                return;
            }

            var alocare = new Alocare
            {
                AlocareId = AlocareId,
                AplicareId = SelectedAplicare.AplicareId,
                StudentId = SelectedStudent.StudentId,
                CameraId = SelectedCamera.CameraId,
                DataAlocare = DataAlocare,
                DataStart = DataStart,
                DataSfarsit = DataSfarsit,
                ObservatiiAdmin = ObservatiiAdmin
            };

            try
            {
                IsBusy = true;
                bool success;

                if (AlocareId > 0)
                {
                    success = await _apiService.UpdateAlocareAsync(alocare);
                }
                else
                {
                    var created = await _apiService.CreateAlocareAsync(alocare);
                    success = created != null;
                }

                if (success)
                {
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    ErrorMessage = "Nu s-a putut salva alocarea.";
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
