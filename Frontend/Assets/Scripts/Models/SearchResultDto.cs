using System;

namespace ThreeDEducation.Models
{
    [Serializable]
    public class SearchResultDto
    {
        public int Id;
        public string Name;
        public string Type;
        public double Latitude;
        public double Longitude;
    }
}
