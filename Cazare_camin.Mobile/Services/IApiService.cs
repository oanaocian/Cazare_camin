using Cazare_camin.Shared.Models;

namespace Cazare_camin.Mobile.Services
{
    public interface IApiService
    {
        // Auth
        Task<LoginResponse> LoginAsync(string email, string password);
        Task<LoginResponse> RegisterAsync(string email, string password, string confirmPassword);
        
        // Students
        Task<List<Student>> GetStudentiAsync();
        Task<Student?> GetStudentAsync(int id);
        Task<Student?> CreateStudentAsync(Student student);
        Task<bool> UpdateStudentAsync(Student student);
        Task<bool> DeleteStudentAsync(int id);
        
        // Camine
        Task<List<Camin>> GetCamineAsync();
        Task<Camin?> GetCaminAsync(int id);
        Task<Camin?> CreateCaminAsync(Camin camin);
        Task<bool> UpdateCaminAsync(Camin camin);
        Task<bool> DeleteCaminAsync(int id);
        
        // Camere
        Task<List<Camera>> GetCamereAsync();
        Task<Camera?> GetCameraAsync(int id);
        Task<Camera?> CreateCameraAsync(Camera camera);
        Task<bool> UpdateCameraAsync(Camera camera);
        Task<bool> DeleteCameraAsync(int id);
        
        // Aplicari
        Task<List<Aplicare>> GetAplicariAsync();
        Task<Aplicare?> GetAplicareAsync(int id);
        Task<Aplicare?> CreateAplicareAsync(Aplicare aplicare);
        Task<bool> UpdateAplicareAsync(Aplicare aplicare);
        Task<bool> DeleteAplicareAsync(int id);
        
        // Alocari
        Task<List<Alocare>> GetAlocariAsync();
        Task<Alocare?> GetAlocareAsync(int id);
        Task<Alocare?> CreateAlocareAsync(Alocare alocare);
        Task<bool> UpdateAlocareAsync(Alocare alocare);
        Task<bool> DeleteAlocareAsync(int id);
        
        // Plati
        Task<List<Plata>> GetPlatiAsync();
        Task<Plata?> GetPlataAsync(int id);
        Task<Plata?> CreatePlataAsync(Plata plata);
        Task<bool> UpdatePlataAsync(Plata plata);
        Task<bool> DeletePlataAsync(int id);
    }
}
