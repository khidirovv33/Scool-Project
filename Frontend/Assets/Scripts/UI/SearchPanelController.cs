using System.Collections.Generic;
using TMPro;
using UnityEngine;
using ThreeDEducation.CameraControl;
using ThreeDEducation.Models;
using ThreeDEducation.Services;

namespace ThreeDEducation.UI
{
    /// <summary>Search → Result → Camera FlyTo → Highlight → Information Panel (раздел 16 ТЗ).</summary>
    public class SearchPanelController : MonoBehaviour
    {
        [SerializeField] private TMP_InputField searchInput;
        [SerializeField] private Transform resultsContainer;
        [SerializeField] private SearchResultItem resultItemPrefab;
        [SerializeField] private CameraController cameraController;
        [SerializeField] private InformationPanelController informationPanel;
        [SerializeField] private float flyToZoom = 6f;

        private ISearchService _searchService;
        private GeoObjectResolver _resolver;
        private readonly List<SearchResultItem> _spawnedItems = new List<SearchResultItem>();

        public void Initialize(ISearchService searchService, GeoObjectResolver resolver)
        {
            _searchService = searchService;
            _resolver = resolver;

            if (searchInput != null)
            {
                searchInput.onValueChanged.AddListener(OnSearchTextChanged);
            }
        }

        private async void OnSearchTextChanged(string term)
        {
            ClearResults();

            if (string.IsNullOrWhiteSpace(term) || term.Length < 2)
            {
                return;
            }

            var results = await _searchService.SearchAsync(term);

            foreach (var result in results)
            {
                if (resultItemPrefab == null || resultsContainer == null)
                {
                    continue;
                }

                var item = Instantiate(resultItemPrefab, resultsContainer);
                item.Bind(result, OnResultSelected);
                _spawnedItems.Add(item);
            }
        }

        private async void OnResultSelected(SearchResultDto result)
        {
            cameraController?.FlyToLocation(result.Latitude, result.Longitude, flyToZoom);

            if (informationPanel != null && _resolver != null)
            {
                var details = await _resolver.ResolveAsync(result.Id, result.Type);
                informationPanel.Show(details);
            }

            ClearResults();

            if (searchInput != null)
            {
                searchInput.text = string.Empty;
            }
        }

        private void ClearResults()
        {
            foreach (var item in _spawnedItems)
            {
                if (item != null)
                {
                    Destroy(item.gameObject);
                }
            }

            _spawnedItems.Clear();
        }
    }
}
