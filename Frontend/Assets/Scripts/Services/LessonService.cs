using System.Collections.Generic;
using System.Threading.Tasks;
using ThreeDEducation.API;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public class LessonService : ILessonService
    {
        private readonly ApiClient _apiClient;

        public LessonService(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public Task<List<LessonDto>> GetLessonsAsync()
        {
            return _apiClient.GetAsync<List<LessonDto>>("/api/lessons");
        }

        public Task<LessonDto> GetLessonAsync(int id)
        {
            return _apiClient.GetAsync<LessonDto>($"/api/lessons/{id}");
        }

        public Task<LessonDto> CreateLessonAsync(string title, string description)
        {
            var request = new CreateLessonRequest { Title = title, Description = description };
            return _apiClient.PostAsync<CreateLessonRequest, LessonDto>("/api/lessons", request);
        }

        public Task<LessonDto> UpdateLessonAsync(int id, string title, string description)
        {
            var request = new UpdateLessonRequest { Title = title, Description = description };
            return _apiClient.PutAsync<UpdateLessonRequest, LessonDto>($"/api/lessons/{id}", request);
        }

        public Task DeleteLessonAsync(int id)
        {
            return _apiClient.DeleteAsync($"/api/lessons/{id}");
        }

        public Task<LessonStepDto> CreateStepAsync(int lessonId, LessonStepRequest request)
        {
            return _apiClient.PostAsync<LessonStepRequest, LessonStepDto>($"/api/lessons/{lessonId}/steps", request);
        }

        public Task<LessonStepDto> UpdateStepAsync(int lessonId, int stepId, LessonStepRequest request)
        {
            return _apiClient.PutAsync<LessonStepRequest, LessonStepDto>($"/api/lessons/{lessonId}/steps/{stepId}", request);
        }

        public Task DeleteStepAsync(int lessonId, int stepId)
        {
            return _apiClient.DeleteAsync($"/api/lessons/{lessonId}/steps/{stepId}");
        }
    }
}
