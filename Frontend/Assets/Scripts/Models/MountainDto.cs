using System;

namespace ThreeDEducation.Models
{
    [Serializable]
    public class MountainDto
    {
        public int Id;
        public string Name;
        public double Height;
        public double Latitude;
        public double Longitude;
        public string Description;
        public int CountryId;
    }
}
