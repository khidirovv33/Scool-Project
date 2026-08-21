using System;

namespace ThreeDEducation.Models
{
    [Serializable]
    public class LessonStepDto
    {
        public int Id;
        public int Order;
        public string Title;
        public string Description;
        public double Latitude;
        public double Longitude;
        public float Zoom;
        public int? ObjectId;
        public string ObjectType;
        public int Duration;
        public int LessonId;
    }
}
