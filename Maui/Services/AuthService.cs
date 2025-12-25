using Maui.Models;

namespace Maui.Services
{
    public class AuthService
    {
        private readonly ApiService _apiService;

        public AuthService(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<ApiResponse<AuthResponse>> LoginAsync(string login, string password)
        {
            var request = new LoginRequest
            {
                Login = login,
                Password = password
            };

            var response = await _apiService.PostAsync<LoginRequest, AuthResponse>("auth/login", request);

            if (response.Success && response.Data != null)
            {
                PreferencesService.AccessToken = response.Data.Token;
                PreferencesService.RefreshToken = response.Data.RefreshToken;
                PreferencesService.UserId = response.Data.User.Id;
                PreferencesService.UserLogin = response.Data.User.Login;
                PreferencesService.UserRole = response.Data.User.Role;
            }

            return response;
        }

        public async Task<ApiResponse<AuthResponse>> RegisterAsync(string login, string email, string password)
        {
            var request = new RegisterRequest
            {
                Login = login,
                Email = email,
                Password = password
            };

            return await _apiService.PostAsync<RegisterRequest, AuthResponse>("auth/register", request);
        }

        public void Logout()
        {
            PreferencesService.ClearUserData();
        }
    }
}