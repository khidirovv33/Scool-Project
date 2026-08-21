using System;

namespace ThreeDEducation.Models
{
    [Serializable]
    public class CreateLessonRequest
    {
        public string Title;
        public string Description;
    }

    [Serializable]
    public class UpdateLessonRequest
    {
        public string Title;
        public string Description;
    }

    [Serializable]
    public class LessonStepRequest
    {
        public int Order;
        public string Title;
        public string Description;
        public double Latitude;
        public double Longitude;
        public float Zoom;
        public int? ObjectId;
        public string ObjectType;
        public int Duration;
    }
}
