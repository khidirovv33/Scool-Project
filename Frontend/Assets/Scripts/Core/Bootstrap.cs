using UnityEngine;
using ThreeDEducation.API;
using ThreeDEducation.Geography;
using ThreeDEducation.Services;
using ThreeDEducation.UI;

namespace ThreeDEducation.Core
{
    /// <summary>
    /// Composition root: создаёт ApiClient и все сервисы, связывает их с контроллерами сцены.
    /// Разместить один раз на сцене (например, на объекте "GameManager") и проставить ссылки в инспекторе.
    /// </summary>
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private string apiBaseUrl = "https://localhost:5001";

        [Header("Scene references")]
        [SerializeField] private ObjectSelector objectSelector;
        [SerializeField] private InformationPanelController informationPanel;
        [SerializeField] private SearchPanelController searchPanel;
        [SerializeField] private LoginPanelController loginPanel;

        public ApiClient ApiClient { get; private set; }
        public IAuthService AuthService { get; private set; }
        public ICountryService CountryService { get; private set; }
        public ICityService CityService { get; private set; }
        public IMountainService MountainService { get; private set; }
        public IRiverService RiverService { get; private set; }
        public ILakeService LakeService { get; private set; }
        public IOceanService OceanService { get; private set; }
        public ISeaService SeaService { get; private set; }
        public ISearchService SearchService { get; private set; }
        public ILessonService LessonService { get; private set; }
        public IQuestionService QuestionService { get; private set; }
        public GeoObjectResolver GeoObjectResolver { get; private set; }

        private void Awake()
        {
            ApiClient = new ApiClient(apiBaseUrl);

            AuthService = new AuthService(ApiClient);
            CountryService = new CountryService(ApiClient);
            CityService = new CityService(ApiClient);
            MountainService = new MountainService(ApiClient);
            RiverService = new RiverService(ApiClient);
            LakeService = new LakeService(ApiClient);
            OceanService = new OceanService(ApiClient);
            SeaService = new SeaService(ApiClient);
            SearchService = new SearchService(ApiClient);
            LessonService = new LessonService(ApiClient);
            QuestionService = new QuestionService(ApiClient);

            GeoObjectResolver = new GeoObjectResolver(
                CountryService, CityService, MountainService, RiverService, LakeService, OceanService, SeaService);

            if (informationPanel != null && objectSelector != null)
            {
                informationPanel.Initialize(GeoObjectResolver, objectSelector);
            }

            if (searchPanel != null)
            {
                searchPanel.Initialize(SearchService, GeoObjectResolver);
            }

            if (loginPanel != null)
            {
                loginPanel.Initialize(AuthService);
            }
        }
    }
}
