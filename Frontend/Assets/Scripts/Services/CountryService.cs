using System.Collections.Generic;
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

        public Task<List<CountryDto>> GetCountriesAsync()
        {
            return _apiClient.GetAsync<List<CountryDto>>("/api/countries");
        }

        public Task<CountryDto> GetCountryAsync(int id)
        {
            return _apiClient.GetAsync<CountryDto>($"/api/countries/{id}");
        }
    }
}
