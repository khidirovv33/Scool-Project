using System;

namespace ThreeDEducation.Models
{
    [Serializable]
    public class AnswerDto
    {
        public int Id;
        public string Text;
        public bool IsCorrect;
    }
}
