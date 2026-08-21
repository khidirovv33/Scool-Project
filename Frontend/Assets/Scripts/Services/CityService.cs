using System.Threading.Tasks;
using ThreeDEducation.API;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public class CityService : ICityService
    {
        private readonly ApiClient _apiClient;

        public CityService(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public Task<PagedResult<CityDto>> GetCitiesAsync(int page = 1, int pageSize = 20)
        {
            return _apiClient.GetAsync<PagedResult<CityDto>>($"/api/cities?page={page}&pageSize={pageSize}");
        }

        public Task<CityDto> GetCityAsync(int id)
        {
            return _apiClient.GetAsync<CityDto>($"/api/cities/{id}");
        }
    }
}
