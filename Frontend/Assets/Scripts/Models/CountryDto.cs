using System;

namespace ThreeDEducation.Models
{
    [Serializable]
    public class CountryDto
    {
        public int Id;
        public string Name;
        public string Code;
        public string Capital;
        public decimal Area;
        public long Population;
        public string Description;
        public double Latitude;
        public double Longitude;
    }
}
