using System.Threading.Tasks;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public interface IAuthService
    {
        Task<UserDto> RegisterAsync(string firstName, string lastName, string email, string password);
        Task<AuthResultDto> LoginAsync(string email, string password);
        Task<AuthResultDto> RefreshAsync();
        Task LogoutAsync();
        bool IsLoggedIn { get; }
    }
}
