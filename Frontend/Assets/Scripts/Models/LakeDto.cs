using System;

namespace ThreeDEducation.Models
{
    [Serializable]
    public class LakeDto
    {
        public int Id;
        public string Name;
        public double Area;
        public double Depth;
        public string Description;
        public double Latitude;
        public double Longitude;
    }
}
