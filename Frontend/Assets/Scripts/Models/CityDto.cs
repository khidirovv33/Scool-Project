using System;

namespace ThreeDEducation.Models
{
    [Serializable]
    public class CityDto
    {
        public int Id;
        public string Name;
        public int CountryId;
        public long Population;
        public double Latitude;
        public double Longitude;
        public string Description;
    }
}
