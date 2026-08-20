using System.Threading.Tasks;
using ThreeDEducation.API;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public class CountryService : ICountryService
    {
        private readonly ApiClient _apiClient;

        public CountryService(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public Task<PagedResult<CountryDto>> GetCountriesAsync(int page = 1, int pageSize = 20)
        {
            return _apiClient.GetAsync<PagedResult<CountryDto>>($"/api/countries?page={page}&pageSize={pageSize}");
        }

        public Task<CountryDto> GetCountryAsync(int id)
        {
            return _apiClient.GetAsync<CountryDto>($"/api/countries/{id}");
        }
    }
}
