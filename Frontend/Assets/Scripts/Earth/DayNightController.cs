using UnityEngine;

namespace ThreeDEducation.Earth
{
    /// <summary>
    /// Раздел 19 ТЗ, минимальная версия: ручное переключение День/Ночь.
    /// Реальное положение Солнца и автоматическая смена — следующая версия.
    /// </summary>
    public class DayNightController : MonoBehaviour
    {
        [SerializeField] private Light sunLight;
        [SerializeField] private float dayIntensity = 1.2f;
        [SerializeField] private float nightIntensity = 0.05f;
        [SerializeField] private Vector3 dayRotation = new Vector3(50f, -30f, 0f);
        [SerializeField] private Vector3 nightRotation = new Vector3(-50f, 150f, 0f);

        public bool IsDay { get; private set; } = true;

        private void Start()
        {
            Apply();
        }

        public void Toggle() => SetDay(!IsDay);

        public void SetDay(bool isDay)
        {
            IsDay = isDay;
            Apply();
        }

        private void Apply()
        {
            if (sunLight == null)
            {
                return;
            }

            sunLight.intensity = IsDay ? dayIntensity : nightIntensity;
            sunLight.transform.rotation = Quaternion.Euler(IsDay ? dayRotation : nightRotation);
        }
    }
}
