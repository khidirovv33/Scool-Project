using System.Collections.Generic;
using System.Threading.Tasks;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public interface IQuestionService
    {
        Task<List<QuestionDto>> GetStepQuestionsAsync(int lessonStepId);
        Task<QuestionDto> GetQuestionAsync(int id);
        Task<QuestionDto> CreateQuestionAsync(int lessonStepId, QuestionRequest request);
        Task<QuestionDto> UpdateQuestionAsync(int id, QuestionRequest request);
        Task DeleteQuestionAsync(int id);
    }
}
