using System.Collections.Generic;
using System.Threading.Tasks;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public interface IMountainService
    {
        Task<List<MountainDto>> GetMountainsAsync();
        Task<MountainDto> GetMountainAsync(int id);
    }
}
