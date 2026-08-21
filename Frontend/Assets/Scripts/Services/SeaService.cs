using System.Collections.Generic;
using System.Threading.Tasks;
using ThreeDEducation.API;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public class SeaService : ISeaService
    {
        private readonly ApiClient _apiClient;

        public SeaService(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public Task<List<SeaDto>> GetSeasAsync()
        {
            return _apiClient.GetAsync<List<SeaDto>>("/api/seas");
        }

        public Task<SeaDto> GetSeaAsync(int id)
        {
            return _apiClient.GetAsync<SeaDto>($"/api/seas/{id}");
        }
    }
}
