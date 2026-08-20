using System.Collections.Generic;
using System.Threading.Tasks;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public interface ICountryService
    {
        Task<List<CountryDto>> GetCountriesAsync();
        Task<CountryDto> GetCountryAsync(int id);
    }
}
