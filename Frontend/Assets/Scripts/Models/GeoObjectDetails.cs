using System.Collections.Generic;

namespace ThreeDEducation.Models
{
    /// <summary>Единый вид данных объекта для Information Panel, независимо от исходного типа DTO (раздел 15 ТЗ).</summary>
    public class GeoObjectDetails
    {
        public int Id;
        public string Type;
        public string Name;
        public string Description;
        public double Latitude;
        public double Longitude;

        /// <summary>Пары "подпись — значение" (Столица/Душанбе, Площадь/143 100 км² и т.д.).</summary>
        public List<(string Label, string Value)> Stats = new List<(string, string)>();

        public static GeoObjectDetails FromCountry(CountryDto dto) => new GeoObjectDetails
        {
            Id = dto.Id, Type = "Country", Name = dto.Name, Description = dto.Description,
            Latitude = dto.Latitude, Longitude = dto.Longitude,
            Stats =
            {
                ("Столица", dto.Capital),
                ("Площадь", $"{dto.Area:N0} км²"),
                ("Население", $"{dto.Population:N0}")
            }
        };

        public static GeoObjectDetails FromCity(CityDto dto) => new GeoObjectDetails
        {
            Id = dto.Id, Type = "City", Name = dto.Name, Description = dto.Description,
            Latitude = dto.Latitude, Longitude = dto.Longitude,
            Stats = { ("Население", $"{dto.Population:N0}") }
        };

        public static GeoObjectDetails FromMountain(MountainDto dto) => new GeoObjectDetails
        {
            Id = dto.Id, Type = "Mountain", Name = dto.Name, Description = dto.Description,
            Latitude = dto.Latitude, Longitude = dto.Longitude,
            Stats = { ("Высота", $"{dto.Height:N0} м") }
        };

        public static GeoObjectDetails FromRiver(RiverDto dto) => new GeoObjectDetails
        {
            Id = dto.Id, Type = "River", Name = dto.Name, Description = dto.Description,
            Latitude = dto.Latitude, Longitude = dto.Longitude,
            Stats = { ("Длина", $"{dto.Length:N0} км") }
        };

        public static GeoObjectDetails FromLake(LakeDto dto) => new GeoObjectDetails
        {
            Id = dto.Id, Type = "Lake", Name = dto.Name, Description = dto.Description,
            Latitude = dto.Latitude, Longitude = dto.Longitude,
            Stats = { ("Площадь", $"{dto.Area:N0} км²"), ("Глубина", $"{dto.Depth:N0} м") }
        };

        public static GeoObjectDetails FromOcean(OceanDto dto) => new GeoObjectDetails
        {
            Id = dto.Id, Type = "Ocean", Name = dto.Name, Description = dto.Description,
            Latitude = dto.Latitude, Longitude = dto.Longitude,
            Stats = { ("Площадь", $"{dto.Area:N0} км²") }
        };

        public static GeoObjectDetails FromSea(SeaDto dto) => new GeoObjectDetails
        {
            Id = dto.Id, Type = "Sea", Name = dto.Name, Description = dto.Description,
            Latitude = dto.Latitude, Longitude = dto.Longitude,
            Stats = { ("Площадь", $"{dto.Area:N0} км²") }
        };
    }
}
