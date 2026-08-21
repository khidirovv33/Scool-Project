using System.Collections.Generic;
using System.Threading.Tasks;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public interface IOceanService
    {
        Task<List<OceanDto>> GetOceansAsync();
        Task<OceanDto> GetOceanAsync(int id);
    }
}
