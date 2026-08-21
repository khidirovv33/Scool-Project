using System.Collections.Generic;
using System.Threading.Tasks;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public interface ILakeService
    {
        Task<List<LakeDto>> GetLakesAsync();
        Task<LakeDto> GetLakeAsync(int id);
    }
}
