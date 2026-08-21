using System.Threading.Tasks;
using ThreeDEducation.API;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApiClient _apiClient;

        public AuthService(ApiClient apiClient)
        {
            _apiClient = apiClient;

            if (TokenStore.HasTokens())
            {
                _apiClient.SetAccessToken(TokenStore.GetAccessToken());
            }
        }

        public bool IsLoggedIn => TokenStore.HasTokens();

        public Task<UserDto> RegisterAsync(string firstName, string lastName, string email, string password)
        {
            var request = new RegisterRequest { FirstName = firstName, LastName = lastName, Email = email, Password = password };
            return _apiClient.PostAsync<RegisterRequest, UserDto>("/api/auth/register", request);
        }

        public async Task<AuthResultDto> LoginAsync(string email, string password)
        {
            var request = new LoginRequest { Email = email, Password = password };
            var result = await _apiClient.PostAsync<LoginRequest, AuthResultDto>("/api/auth/login", request);

            TokenStore.Save(result);
            _apiClient.SetAccessToken(result.AccessToken);

            return result;
        }

        public async Task<AuthResultDto> RefreshAsync()
        {
            var request = new RefreshRequest { RefreshToken = TokenStore.GetRefreshToken() };
            var result = await _apiClient.PostAsync<RefreshRequest, AuthResultDto>("/api/auth/refresh", request);

            TokenStore.Save(result);
            _apiClient.SetAccessToken(result.AccessToken);

            return result;
        }

        public async Task LogoutAsync()
        {
            var request = new RefreshRequest { RefreshToken = TokenStore.GetRefreshToken() };
            await _apiClient.PostAsync<RefreshRequest, object>("/api/auth/logout", request);

            TokenStore.Clear();
            _apiClient.SetAccessToken(null);
        }
    }
}
