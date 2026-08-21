using System.Collections.Generic;
using System.Threading.Tasks;
using ThreeDEducation.API;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public class OceanService : IOceanService
    {
        private readonly ApiClient _apiClient;

        public OceanService(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public Task<List<OceanDto>> GetOceansAsync()
        {
            return _apiClient.GetAsync<List<OceanDto>>("/api/oceans");
        }

        public Task<OceanDto> GetOceanAsync(int id)
        {
            return _apiClient.GetAsync<OceanDto>($"/api/oceans/{id}");
        }
    }
}
