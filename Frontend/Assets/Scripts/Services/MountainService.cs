using System.Collections.Generic;
using System.Threading.Tasks;
using ThreeDEducation.API;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public class MountainService : IMountainService
    {
        private readonly ApiClient _apiClient;

        public MountainService(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public Task<List<MountainDto>> GetMountainsAsync()
        {
            return _apiClient.GetAsync<List<MountainDto>>("/api/mountains");
        }

        public Task<MountainDto> GetMountainAsync(int id)
        {
            return _apiClient.GetAsync<MountainDto>($"/api/mountains/{id}");
        }
    }
}
