using System.Collections.Generic;
using System.Threading.Tasks;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public interface ICountryService
    {
        Task<PagedResult<CountryDto>> GetCountriesAsync(int page = 1, int pageSize = 20);
        Task<CountryDto> GetCountryAsync(int id);
        Task<List<CityDto>> GetCitiesByCountryAsync(int countryId);
        Task<List<MountainDto>> GetMountainsByCountryAsync(int countryId);
    }
}
