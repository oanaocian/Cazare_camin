using Cazare_camin.Mobile.Services;
using Cazare_camin.Shared.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Cazare_camin.Mobile.ViewModels
{
    public partial class StudentiViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;

        [ObservableProperty]
        private ObservableCollection<Student> _studenti = new();

        [ObservableProperty]
        private Student? _selectedStudent;

        public StudentiViewModel(ApiService apiService)
        {
            _apiService = apiService;
            Title = "Studenți";
        }

        [RelayCommand]
        public async Task LoadStudentiAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                var list = await _apiService.GetStudentiAsync();
                Studenti.Clear();
                foreach (var item in list)
                {
                    Studenti.Add(item);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Eroare", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task GoToDetailAsync(Student? student)
        {
            if (student == null) return;
            await Shell.Current.GoToAsync($"studentDetail?id={student.StudentId}");
        }

        [RelayCommand]
        private async Task AddStudentAsync()
        {
            await Shell.Current.GoToAsync("studentDetail?id=0");
        }

        [RelayCommand]
        private async Task DeleteStudentAsync(Student student)
        {
            var confirm = await Shell.Current.DisplayAlert("Confirmare", 
                $"Șterge studentul {student.Nume} {student.Prenume}?", "Da", "Nu");
            
            if (confirm)
            {
                var result = await _apiService.DeleteStudentAsync(student.StudentId);
                if (result)
                {
                    Studenti.Remove(student);
                }
                else
                {
                    await Shell.Current.DisplayAlert("Eroare", "Nu s-a putut șterge studentul.", "OK");
                }
            }
        }
    }

    [QueryProperty(nameof(StudentId), "id")]
    public partial class StudentDetailViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;
        
        [ObservableProperty]
        private int _studentId;

        [ObservableProperty]
        private string _nume = string.Empty;

        [ObservableProperty]
        private string _prenume = string.Empty;

        [ObservableProperty]
        private string _email = string.Empty;

        [ObservableProperty]
        private string _telefon = string.Empty;

        [ObservableProperty]
        private string _facultate = string.Empty;

        [ObservableProperty]
        private int _anStudiu = 1;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        public StudentDetailViewModel(ApiService apiService)
        {
            _apiService = apiService;
            Title = "Student";
        }

        partial void OnStudentIdChanged(int value)
        {
            if (value > 0)
            {
                LoadStudentCommand.Execute(null);
            }
        }

        [RelayCommand]
        private async Task LoadStudentAsync()
        {
            if (StudentId <= 0) return;

            try
            {
                IsBusy = true;
                var student = await _apiService.GetStudentAsync(StudentId);
                if (student != null)
                {
                    Nume = student.Nume;
                    Prenume = student.Prenume;
                    Email = student.Email;
                    Telefon = student.Telefon;
                    Facultate = student.Facultate;
                    AnStudiu = student.AnStudiu;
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

            // Validation
            if (string.IsNullOrWhiteSpace(Nume))
            {
                ErrorMessage = "Numele este obligatoriu.";
                return;
            }
            if (string.IsNullOrWhiteSpace(Prenume))
            {
                ErrorMessage = "Prenumele este obligatoriu.";
                return;
            }
            if (string.IsNullOrWhiteSpace(Email))
            {
                ErrorMessage = "Email-ul este obligatoriu.";
                return;
            }
            if (string.IsNullOrWhiteSpace(Telefon))
            {
                ErrorMessage = "Telefonul este obligatoriu.";
                return;
            }
            if (string.IsNullOrWhiteSpace(Facultate))
            {
                ErrorMessage = "Facultatea este obligatorie.";
                return;
            }
            if (AnStudiu < 1 || AnStudiu > 6)
            {
                ErrorMessage = "Anul de studiu trebuie să fie între 1 și 6.";
                return;
            }

            var student = new Student
            {
                StudentId = StudentId,
                Nume = Nume,
                Prenume = Prenume,
                Email = Email,
                Telefon = Telefon,
                Facultate = Facultate,
                AnStudiu = AnStudiu
            };

            try
            {
                IsBusy = true;
                bool success;
                
                if (StudentId > 0)
                {
                    success = await _apiService.UpdateStudentAsync(student);
                }
                else
                {
                    var created = await _apiService.CreateStudentAsync(student);
                    success = created != null;
                }

                if (success)
                {
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    ErrorMessage = "Nu s-a putut salva studentul.";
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
