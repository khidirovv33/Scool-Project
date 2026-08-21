using System.Threading.Tasks;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public interface ICityService
    {
        Task<PagedResult<CityDto>> GetCitiesAsync(int page = 1, int pageSize = 20);
        Task<CityDto> GetCityAsync(int id);
    }
}
