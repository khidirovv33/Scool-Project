using System.Threading.Tasks;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public interface ICountryService
    {
        Task<PagedResult<CountryDto>> GetCountriesAsync(int page = 1, int pageSize = 20);
        Task<CountryDto> GetCountryAsync(int id);
    }
}
