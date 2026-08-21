using System;
using System.Collections.Generic;

namespace ThreeDEducation.Models
{
    [Serializable]
    public class LessonDto
    {
        public int Id;
        public string Title;
        public string Description;
        public int TeacherId;
        public DateTime CreatedAt;
        public DateTime UpdatedAt;
        public List<LessonStepDto> Steps = new List<LessonStepDto>();
    }
}
