using System.Collections.Generic;
using System.Threading.Tasks;
using ThreeDEducation.API;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public class RiverService : IRiverService
    {
        private readonly ApiClient _apiClient;

        public RiverService(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public Task<List<RiverDto>> GetRiversAsync()
        {
            return _apiClient.GetAsync<List<RiverDto>>("/api/rivers");
        }

        public Task<RiverDto> GetRiverAsync(int id)
        {
            return _apiClient.GetAsync<RiverDto>($"/api/rivers/{id}");
        }
    }
}
