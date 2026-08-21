using System;
using System.Collections.Generic;

namespace ThreeDEducation.Models
{
    [Serializable]
    public class QuestionDto
    {
        public int Id;
        public string Text;
        public string Type;
        public int LessonStepId;
        public List<AnswerDto> Answers = new List<AnswerDto>();
    }
}
