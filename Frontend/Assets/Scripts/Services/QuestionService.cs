using System.Collections.Generic;
using System.Threading.Tasks;
using ThreeDEducation.API;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public class QuestionService : IQuestionService
    {
        private readonly ApiClient _apiClient;

        public QuestionService(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public Task<List<QuestionDto>> GetStepQuestionsAsync(int lessonStepId)
        {
            return _apiClient.GetAsync<List<QuestionDto>>($"/api/lesson-steps/{lessonStepId}/questions");
        }

        public Task<QuestionDto> GetQuestionAsync(int id)
        {
            return _apiClient.GetAsync<QuestionDto>($"/api/questions/{id}");
        }

        public Task<QuestionDto> CreateQuestionAsync(int lessonStepId, QuestionRequest request)
        {
            return _apiClient.PostAsync<QuestionRequest, QuestionDto>($"/api/lesson-steps/{lessonStepId}/questions", request);
        }

        public Task<QuestionDto> UpdateQuestionAsync(int id, QuestionRequest request)
        {
            return _apiClient.PutAsync<QuestionRequest, QuestionDto>($"/api/questions/{id}", request);
        }

        public Task DeleteQuestionAsync(int id)
        {
            return _apiClient.DeleteAsync($"/api/questions/{id}");
        }
    }
}
