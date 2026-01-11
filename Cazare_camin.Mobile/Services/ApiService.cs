using Cazare_camin.Shared.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Cazare_camin.Mobile.Services
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private string? _token;

#if WINDOWS
        private const string BaseUrl = "https://localhost:7272/api";
#elif ANDROID
        private const string BaseUrl = "https://10.0.2.2:7272/api";
#else
        private const string BaseUrl = "http://localhost:5004/api";
#endif

        public ApiService()
        {
#if WINDOWS || ANDROID
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };
            _httpClient = new HttpClient(handler);
#else
    _httpClient = new HttpClient();
#endif

            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }


        public void SetToken(string token)
        {
            _token = token;
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        public string? GetToken() => _token;

        #region Auth
        public async Task<LoginResponse> LoginAsync(string email, string password)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}/Auth/login", 
                    new LoginRequest { Email = email, Password = password });
                
                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                if (result?.Success == true && result.Token != null)
                {
                    SetToken(result.Token);
                }
                return result ?? new LoginResponse { Success = false, Message = "Eroare necunoscută" };
            }
            catch (Exception ex)
            {
                return new LoginResponse { Success = false, Message = $"Eroare conexiune: {ex.Message}" };
            }
        }

        public async Task<LoginResponse> RegisterAsync(string email, string password, string confirmPassword)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}/Auth/register",
                    new RegisterRequest { Email = email, Password = password, ConfirmPassword = confirmPassword });
                
                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                if (result?.Success == true && result.Token != null)
                {
                    SetToken(result.Token);
                }
                return result ?? new LoginResponse { Success = false, Message = "Eroare necunoscută" };
            }
            catch (Exception ex)
            {
                return new LoginResponse { Success = false, Message = $"Eroare conexiune: {ex.Message}" };
            }
        }
        #endregion

        #region Generic CRUD Methods
        private async Task<List<T>> GetListAsync<T>(string endpoint)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/{endpoint}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    
                    var options = new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        PropertyNamingPolicy = null
                    };
                    
                    return System.Text.Json.JsonSerializer.Deserialize<List<T>>(json, options) ?? new List<T>();
                }
                
                return new List<T>();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Eroare Client", ex.Message, "OK");
                return new List<T>();
            }
        }

        private async Task<T?> GetAsync<T>(string endpoint, int id) where T : class
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/{endpoint}/{id}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<T>();
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        private async Task<T?> CreateAsync<T>(string endpoint, T item) where T : class
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}/{endpoint}", item);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<T>();
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        private async Task<bool> UpdateAsync<T>(string endpoint, int id, T item)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/{endpoint}/{id}", item);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        private async Task<bool> DeleteAsync(string endpoint, int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{BaseUrl}/{endpoint}/{id}");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region Students
        public Task<List<Student>> GetStudentiAsync() => GetListAsync<Student>("Studenti");
        public Task<Student?> GetStudentAsync(int id) => GetAsync<Student>("Studenti", id);
        public Task<Student?> CreateStudentAsync(Student student) => CreateAsync("Studenti", student);
        public Task<bool> UpdateStudentAsync(Student student) => UpdateAsync("Studenti", student.StudentId, student);
        public Task<bool> DeleteStudentAsync(int id) => DeleteAsync("Studenti", id);
        #endregion

        #region Camine
        public Task<List<Camin>> GetCamineAsync() => GetListAsync<Camin>("Camine");
        public Task<Camin?> GetCaminAsync(int id) => GetAsync<Camin>("Camine", id);
        public Task<Camin?> CreateCaminAsync(Camin camin) => CreateAsync("Camine", camin);
        public Task<bool> UpdateCaminAsync(Camin camin) => UpdateAsync("Camine", camin.CaminId, camin);
        public Task<bool> DeleteCaminAsync(int id) => DeleteAsync("Camine", id);
        #endregion

        #region Camere
        public Task<List<Camera>> GetCamereAsync() => GetListAsync<Camera>("Camere");
        public Task<Camera?> GetCameraAsync(int id) => GetAsync<Camera>("Camere", id);
        public Task<Camera?> CreateCameraAsync(Camera camera) => CreateAsync("Camere", camera);
        public Task<bool> UpdateCameraAsync(Camera camera) => UpdateAsync("Camere", camera.CameraId, camera);
        public Task<bool> DeleteCameraAsync(int id) => DeleteAsync("Camere", id);
        #endregion

        #region Aplicari
        public Task<List<Aplicare>> GetAplicariAsync() => GetListAsync<Aplicare>("Aplicari");
        public Task<Aplicare?> GetAplicareAsync(int id) => GetAsync<Aplicare>("Aplicari", id);
        public Task<Aplicare?> CreateAplicareAsync(Aplicare aplicare) => CreateAsync("Aplicari", aplicare);
        public Task<bool> UpdateAplicareAsync(Aplicare aplicare) => UpdateAsync("Aplicari", aplicare.AplicareId, aplicare);
        public Task<bool> DeleteAplicareAsync(int id) => DeleteAsync("Aplicari", id);
        #endregion

        #region Alocari
        public Task<List<Alocare>> GetAlocariAsync() => GetListAsync<Alocare>("Alocari");
        public Task<Alocare?> GetAlocareAsync(int id) => GetAsync<Alocare>("Alocari", id);
        public Task<Alocare?> CreateAlocareAsync(Alocare alocare) => CreateAsync("Alocari", alocare);
        public Task<bool> UpdateAlocareAsync(Alocare alocare) => UpdateAsync("Alocari", alocare.AlocareId, alocare);
        public Task<bool> DeleteAlocareAsync(int id) => DeleteAsync("Alocari", id);
        #endregion

        #region Plati
        public Task<List<Plata>> GetPlatiAsync() => GetListAsync<Plata>("Plati");
        public Task<Plata?> GetPlataAsync(int id) => GetAsync<Plata>("Plati", id);
        public Task<Plata?> CreatePlataAsync(Plata plata) => CreateAsync("Plati", plata);
        public Task<bool> UpdatePlataAsync(Plata plata) => UpdateAsync("Plati", plata.PlataId, plata);
        public Task<bool> DeletePlataAsync(int id) => DeleteAsync("Plati", id);
        #endregion
    }
}
