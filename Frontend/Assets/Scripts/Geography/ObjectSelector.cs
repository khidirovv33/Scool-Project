using System;
using UnityEngine;

namespace ThreeDEducation.Geography
{
    /// <summary>Mouse/Touch → Raycast → Object ID (раздел 14 ТЗ).</summary>
    public class ObjectSelector : MonoBehaviour
    {
        [SerializeField] private Camera targetCamera;
        [SerializeField] private LayerMask raycastMask = ~0;
        [SerializeField] private float maxDistance = 1000f;

        public event Action<int, string> ObjectSelected;

        private void Awake()
        {
            if (targetCamera == null)
            {
                targetCamera = Camera.main;
            }
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0) && TryGetPointerPosition(out var screenPosition))
            {
                TrySelectAt(screenPosition);
            }
        }

        private bool TryGetPointerPosition(out Vector3 screenPosition)
        {
            if (Input.touchCount > 0)
            {
                screenPosition = Input.GetTouch(0).position;
                return true;
            }

            screenPosition = Input.mousePosition;
            return true;
        }

        private void TrySelectAt(Vector3 screenPosition)
        {
            if (targetCamera == null)
            {
                return;
            }

            var ray = targetCamera.ScreenPointToRay(screenPosition);

            if (Physics.Raycast(ray, out var hit, maxDistance, raycastMask))
            {
                var marker = hit.collider.GetComponentInParent<GeoObjectMarker>();
                if (marker != null)
                {
                    ObjectSelected?.Invoke(marker.ObjectId, marker.ObjectType);
                }
            }
        }
    }
}
