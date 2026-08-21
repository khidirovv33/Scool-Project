using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ThreeDEducation.Models;

namespace ThreeDEducation.UI
{
    /// <summary>Один пункт списка результатов поиска (раздел 16 ТЗ).</summary>
    public class SearchResultItem : MonoBehaviour
    {
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text typeText;
        [SerializeField] private Button button;

        public void Bind(SearchResultDto result, Action<SearchResultDto> onSelected)
        {
            if (nameText != null) nameText.text = result.Name;
            if (typeText != null) typeText.text = result.Type;

            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => onSelected?.Invoke(result));
            }
        }
    }
}
