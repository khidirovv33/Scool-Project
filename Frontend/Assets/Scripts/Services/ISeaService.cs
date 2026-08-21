using System.Collections.Generic;
using System.Threading.Tasks;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public interface ISeaService
    {
        Task<List<SeaDto>> GetSeasAsync();
        Task<SeaDto> GetSeaAsync(int id);
    }
}
