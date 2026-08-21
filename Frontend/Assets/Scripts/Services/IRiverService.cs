using System.Collections.Generic;
using System.Threading.Tasks;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public interface IRiverService
    {
        Task<List<RiverDto>> GetRiversAsync();
        Task<RiverDto> GetRiverAsync(int id);
    }
}
