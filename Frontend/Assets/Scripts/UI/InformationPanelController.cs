using System.Linq;
using TMPro;
using UnityEngine;
using ThreeDEducation.CameraControl;
using ThreeDEducation.Core;
using ThreeDEducation.Geography;
using ThreeDEducation.Models;
using ThreeDEducation.Services;

namespace ThreeDEducation.UI
{
    /// <summary>Информационная панель (раздел 15 ТЗ): название, статистика, описание, кнопка "Перейти".</summary>
    public class InformationPanelController : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text statsText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private CameraController cameraController;
        [SerializeField] private float flyToZoom = 6f;

        private GeoObjectResolver _resolver;
        private GeoObjectDetails _current;

        public void Initialize(GeoObjectResolver resolver, ObjectSelector selector)
        {
            _resolver = resolver;
            selector.ObjectSelected += OnObjectSelected;
        }

        private async void OnObjectSelected(int id, string type)
        {
            var details = await _resolver.ResolveAsync(id, type);
            Show(details);
        }

        public void Show(GeoObjectDetails details)
        {
            _current = details;
            AppState.Instance.CurrentObject = new SearchResultDto
            {
                Id = details.Id,
                Name = details.Name,
                Type = details.Type,
                Latitude = details.Latitude,
                Longitude = details.Longitude
            };

            if (nameText != null) nameText.text = details.Name;
            if (descriptionText != null) descriptionText.text = details.Description;
            if (statsText != null) statsText.text = string.Join("\n", details.Stats.Select(s => $"{s.Label}: {s.Value}"));

            if (panelRoot != null) panelRoot.SetActive(true);
        }

        public void Close()
        {
            _current = null;
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        /// <summary>Кнопка "Перейти" — плавный перелёт камеры к текущему объекту.</summary>
        public void FlyToCurrentObject()
        {
            if (_current == null || cameraController == null)
            {
                return;
            }

            cameraController.FlyToLocation(_current.Latitude, _current.Longitude, flyToZoom);
        }
    }
}
