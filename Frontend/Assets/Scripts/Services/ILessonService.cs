using System.Collections.Generic;
using System.Threading.Tasks;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    public interface ILessonService
    {
        Task<List<LessonDto>> GetLessonsAsync();
        Task<LessonDto> GetLessonAsync(int id);
        Task<LessonDto> CreateLessonAsync(string title, string description);
        Task<LessonDto> UpdateLessonAsync(int id, string title, string description);
        Task DeleteLessonAsync(int id);

        Task<LessonStepDto> CreateStepAsync(int lessonId, LessonStepRequest request);
        Task<LessonStepDto> UpdateStepAsync(int lessonId, int stepId, LessonStepRequest request);
        Task DeleteStepAsync(int lessonId, int stepId);
    }
}
