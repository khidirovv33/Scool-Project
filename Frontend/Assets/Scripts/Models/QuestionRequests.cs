using System;
using System.Collections.Generic;

namespace ThreeDEducation.Models
{
    [Serializable]
    public class AnswerRequest
    {
        public string Text;
        public bool IsCorrect;
    }

    [Serializable]
    public class QuestionRequest
    {
        public string Text;
        public string Type;
        public List<AnswerRequest> Answers = new List<AnswerRequest>();
    }
}
