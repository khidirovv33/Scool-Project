using System.Collections.Generic;
using System.Threading.Tasks;
using ThreeDEducation.API;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public class LakeService : ILakeService
    {
        private readonly ApiClient _apiClient;

        public LakeService(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public Task<List<LakeDto>> GetLakesAsync()
        {
            return _apiClient.GetAsync<List<LakeDto>>("/api/lakes");
        }

        public Task<LakeDto> GetLakeAsync(int id)
        {
            return _apiClient.GetAsync<LakeDto>($"/api/lakes/{id}");
        }
    }
}
