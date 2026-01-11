using Cazare_camin.Mobile.Services;
using Cazare_camin.Shared.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Cazare_camin.Mobile.ViewModels
{
    public partial class AplicariViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;

        [ObservableProperty]
        private ObservableCollection<Aplicare> _aplicari = new();

        public AplicariViewModel(ApiService apiService)
        {
            _apiService = apiService;
            Title = "Aplicări";
        }

        [RelayCommand]
        public async Task LoadAplicariAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                var list = await _apiService.GetAplicariAsync();
                Aplicari.Clear();
                foreach (var item in list)
                {
                    Aplicari.Add(item);
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task GoToDetailAsync(Aplicare? aplicare)
        {
            if (aplicare == null) return;
            await Shell.Current.GoToAsync($"aplicareDetail?id={aplicare.AplicareId}");
        }

        [RelayCommand]
        private async Task AddAplicareAsync()
        {
            await Shell.Current.GoToAsync("aplicareDetail?id=0");
        }

        [RelayCommand]
        private async Task DeleteAplicareAsync(Aplicare aplicare)
        {
            var confirm = await Shell.Current.DisplayAlert("Confirmare",
                $"Șterge aplicarea pentru {aplicare.NumeStudent}?", "Da", "Nu");

            if (confirm)
            {
                var result = await _apiService.DeleteAplicareAsync(aplicare.AplicareId);
                if (result)
                {
                    Aplicari.Remove(aplicare);
                }
            }
        }
    }

    [QueryProperty(nameof(AplicareId), "id")]
    public partial class AplicareDetailViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;

        [ObservableProperty]
        private int _aplicareId = -1;

        [ObservableProperty]
        private int _studentId;

        [ObservableProperty]
        private DateTime _dataAplicare = DateTime.Today;

        [ObservableProperty]
        private int _preferintaCaminId;

        [ObservableProperty]
        private string? _observatii;

        [ObservableProperty]
        private StatusAplicare _status = StatusAplicare.Pending;

        [ObservableProperty]
        private ObservableCollection<Student> _studenti = new();

        [ObservableProperty]
        private ObservableCollection<Camin> _camine = new();

        [ObservableProperty]
        private Student? _selectedStudent;

        [ObservableProperty]
        private Camin? _selectedCamin;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        public List<StatusAplicare> StatusList => Enum.GetValues<StatusAplicare>().ToList();

        public AplicareDetailViewModel(ApiService apiService)
        {
            _apiService = apiService;
            Title = "Aplicare";
        }

        partial void OnAplicareIdChanged(int value)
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
                foreach (var s in studentiList)
                {
                    Studenti.Add(s);
                }

                var camineList = await _apiService.GetCamineAsync();
                Camine.Clear();
                foreach (var c in camineList)
                {
                    Camine.Add(c);
                }

                if (AplicareId > 0)
                {
                    var aplicare = await _apiService.GetAplicareAsync(AplicareId);
                    if (aplicare != null)
                    {
                        StudentId = aplicare.StudentId;
                        DataAplicare = aplicare.DataAplicare;
                        PreferintaCaminId = aplicare.PreferintaCaminId;
                        Observatii = aplicare.Observatii;
                        Status = aplicare.Status;
                        SelectedStudent = Studenti.FirstOrDefault(s => s.StudentId == StudentId);
                        SelectedCamin = Camine.FirstOrDefault(c => c.CaminId == PreferintaCaminId);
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

            if (SelectedStudent == null)
            {
                ErrorMessage = "Selectează un student.";
                return;
            }
            if (SelectedCamin == null)
            {
                ErrorMessage = "Selectează un cămin preferat.";
                return;
            }

            var aplicare = new Aplicare
            {
                AplicareId = AplicareId,
                StudentId = SelectedStudent.StudentId,
                DataAplicare = DataAplicare,
                PreferintaCaminId = SelectedCamin.CaminId,
                Observatii = Observatii,
                Status = Status
            };

            try
            {
                IsBusy = true;
                bool success;

                if (AplicareId > 0)
                {
                    success = await _apiService.UpdateAplicareAsync(aplicare);
                }
                else
                {
                    var created = await _apiService.CreateAplicareAsync(aplicare);
                    success = created != null;
                }

                if (success)
                {
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    ErrorMessage = "Nu s-a putut salva aplicarea.";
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
