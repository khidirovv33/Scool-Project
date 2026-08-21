using System;
using System.Threading.Tasks;
using ThreeDEducation.Models;

namespace ThreeDEducation.Services
{
    /// <summary>Достаёт полные данные объекта по Id/Type и приводит к единому виду для Information Panel.</summary>
    public class GeoObjectResolver
    {
        private readonly ICountryService _countryService;
        private readonly ICityService _cityService;
        private readonly IMountainService _mountainService;
        private readonly IRiverService _riverService;
        private readonly ILakeService _lakeService;
        private readonly IOceanService _oceanService;
        private readonly ISeaService _seaService;

        public GeoObjectResolver(
            ICountryService countryService,
            ICityService cityService,
            IMountainService mountainService,
            IRiverService riverService,
            ILakeService lakeService,
            IOceanService oceanService,
            ISeaService seaService)
        {
            _countryService = countryService;
            _cityService = cityService;
            _mountainService = mountainService;
            _riverService = riverService;
            _lakeService = lakeService;
            _oceanService = oceanService;
            _seaService = seaService;
        }

        public async Task<GeoObjectDetails> ResolveAsync(int id, string type)
        {
            switch (type)
            {
                case "Country":
                    return GeoObjectDetails.FromCountry(await _countryService.GetCountryAsync(id));
                case "City":
                    return GeoObjectDetails.FromCity(await _cityService.GetCityAsync(id));
                case "Mountain":
                    return GeoObjectDetails.FromMountain(await _mountainService.GetMountainAsync(id));
                case "River":
                    return GeoObjectDetails.FromRiver(await _riverService.GetRiverAsync(id));
                case "Lake":
                    return GeoObjectDetails.FromLake(await _lakeService.GetLakeAsync(id));
                case "Ocean":
                    return GeoObjectDetails.FromOcean(await _oceanService.GetOceanAsync(id));
                case "Sea":
                    return GeoObjectDetails.FromSea(await _seaService.GetSeaAsync(id));
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown geo object type");
            }
        }
    }
}
