using System.Collections.Generic;
using System.Threading.Tasks;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public interface ISearchService
    {
        Task<List<SearchResultDto>> SearchAsync(string term);
    }
}
