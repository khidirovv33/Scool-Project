using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ThreeDEducation.API;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public class SearchService : ISearchService
    {
        private readonly ApiClient _apiClient;

        public SearchService(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public Task<List<SearchResultDto>> SearchAsync(string term)
        {
            var encodedTerm = Uri.EscapeDataString(term ?? string.Empty);
            return _apiClient.GetAsync<List<SearchResultDto>>($"/api/search?q={encodedTerm}");
        }
    }
}
