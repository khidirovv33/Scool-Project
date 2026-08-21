using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ThreeDEducation.Core;

namespace ThreeDEducation.UI
{
    /// <summary>Layer Panel (раздел 17 ТЗ): чекбоксы слоёв карты, переключаемые учителем.</summary>
    public class LayersPanelController : MonoBehaviour
    {
        [Serializable]
        private class LayerToggleBinding
        {
            public Toggle toggle;
            public MapLayer layer;
        }

        [SerializeField] private List<LayerToggleBinding> bindings = new List<LayerToggleBinding>();

        private void Start()
        {
            foreach (var binding in bindings)
            {
                if (binding.toggle == null)
                {
                    continue;
                }

                binding.toggle.isOn = AppState.Instance.HasLayer(binding.layer);

                var layer = binding.layer;
                binding.toggle.onValueChanged.AddListener(isOn => AppState.Instance.ToggleLayer(layer, isOn));
            }
        }
    }
}
