using System.Collections;
using UnityEngine;

namespace ThreeDEducation.CameraControl
{
    /// <summary>
    /// Управляет орбитальной камерой вокруг Земли (Rotate/Zoom/Pan/Reset/FocusOnObject/FlyToLocation).
    /// Использует стандартный Input Manager; переход на новый Input System — отдельная задача в редакторе.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform earthCenter;
        [SerializeField] private float earthRadius = 1f;

        [Header("Zoom")]
        [SerializeField] private float minZoomDistance = 1.5f;
        [SerializeField] private float maxZoomDistance = 15f;
        [SerializeField] private float zoomSpeed = 2f;
        [SerializeField] private float defaultZoomDistance = 8f;

        [Header("Rotate")]
        [SerializeField] private float rotateSpeed = 120f;
        [SerializeField] private float maxAngularSpeed = 360f;

        [Header("Pan")]
        [SerializeField] private float panSpeed = 0.5f;

        [Header("Transitions")]
        [SerializeField] private float smoothTime = 0.5f;

        private float _yaw;
        private float _pitch;
        private float _distance;

        private Coroutine _transitionRoutine;

        public bool IsInTransition => _transitionRoutine != null;

        private void Awake()
        {
            _distance = Mathf.Clamp(defaultZoomDistance, minZoomDistance, maxZoomDistance);
            var angles = transform.eulerAngles;
            _yaw = angles.y;
            _pitch = angles.x;
        }

        private void LateUpdate()
        {
            if (IsInTransition)
            {
                return;
            }

            HandlePointerInput();
            ApplyTransform();
        }

        private void HandlePointerInput()
        {
            if (Input.GetMouseButton(0))
            {
                var dx = Input.GetAxis("Mouse X") * rotateSpeed * Time.deltaTime;
                var dy = Input.GetAxis("Mouse Y") * rotateSpeed * Time.deltaTime;
                Rotate(dx, dy);
            }

            if (Input.GetMouseButton(1))
            {
                var dx = Input.GetAxis("Mouse X") * panSpeed;
                var dy = Input.GetAxis("Mouse Y") * panSpeed;
                Pan(dx, dy);
            }

            var scroll = Input.GetAxis("Mouse ScrollWheel");
            if (!Mathf.Approximately(scroll, 0f))
            {
                Zoom(-scroll * zoomSpeed * 10f);
            }
        }

        /// <summary>Вращение камеры вокруг Земли. deltaYaw/deltaPitch в градусах.</summary>
        public void Rotate(float deltaYaw, float deltaPitch)
        {
            deltaYaw = Mathf.Clamp(deltaYaw, -maxAngularSpeed * Time.deltaTime, maxAngularSpeed * Time.deltaTime);
            deltaPitch = Mathf.Clamp(deltaPitch, -maxAngularSpeed * Time.deltaTime, maxAngularSpeed * Time.deltaTime);

            _yaw += deltaYaw;
            _pitch = Mathf.Clamp(_pitch - deltaPitch, -89f, 89f);
        }

        /// <summary>Изменение дистанции до Земли. Положительное значение — отдалить.</summary>
        public void Zoom(float delta)
        {
            _distance = Mathf.Clamp(_distance + delta, minZoomDistance, maxZoomDistance);
        }

        /// <summary>Смещение точки, вокруг которой вращается камера (Pan).</summary>
        public void Pan(float deltaX, float deltaY)
        {
            if (earthCenter == null)
            {
                return;
            }

            var right = transform.right;
            var up = transform.up;
            earthCenter.position += (-right * deltaX - up * deltaY);
        }

        /// <summary>Мгновенный сброс камеры к виду на всю Землю.</summary>
        public void Reset()
        {
            StopTransition();
            _yaw = 0f;
            _pitch = 20f;
            _distance = defaultZoomDistance;
            ApplyTransform();
        }

        /// <summary>Плавный перелёт камеры к произвольному объекту (используется при выборе объекта).</summary>
        public void FocusOnObject(Transform target, float targetDistance)
        {
            if (target == null)
            {
                return;
            }

            var latLon = CoordinateUtility.PositionToLatLon(target.position, earthCenter != null ? earthCenter.position : Vector3.zero, earthRadius);
            FlyToLocation(latLon.x, latLon.y, targetDistance);
        }

        /// <summary>Плавный перелёт камеры к географическим координатам (используется поиском и уроками).</summary>
        public void FlyToLocation(double latitude, double longitude, float targetDistance, bool instant = false)
        {
            targetDistance = Mathf.Clamp(targetDistance, minZoomDistance, maxZoomDistance);
            var targetYaw = (float)longitude;
            var targetPitch = (float)latitude;

            if (instant)
            {
                StopTransition();
                _yaw = targetYaw;
                _pitch = targetPitch;
                _distance = targetDistance;
                ApplyTransform();
                return;
            }

            StopTransition();
            _transitionRoutine = StartCoroutine(TransitionRoutine(targetYaw, targetPitch, targetDistance));
        }

        private IEnumerator TransitionRoutine(float targetYaw, float targetPitch, float targetDistance)
        {
            var startYaw = _yaw;
            var startPitch = _pitch;
            var startDistance = _distance;
            var elapsed = 0f;

            while (elapsed < smoothTime)
            {
                elapsed += Time.deltaTime;
                var t = Mathf.SmoothStep(0f, 1f, elapsed / smoothTime);

                _yaw = Mathf.LerpAngle(startYaw, targetYaw, t);
                _pitch = Mathf.Lerp(startPitch, targetPitch, t);
                _distance = Mathf.Lerp(startDistance, targetDistance, t);

                ApplyTransform();
                yield return null;
            }

            _yaw = targetYaw;
            _pitch = targetPitch;
            _distance = targetDistance;
            ApplyTransform();

            _transitionRoutine = null;
        }

        private void StopTransition()
        {
            if (_transitionRoutine != null)
            {
                StopCoroutine(_transitionRoutine);
                _transitionRoutine = null;
            }
        }

        private void ApplyTransform()
        {
            var center = earthCenter != null ? earthCenter.position : Vector3.zero;
            var rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            // Смещение вдоль forward камеры: offset = rotation * (0,0,+distance) так, чтобы
            // position = center - offset давало камеру, направленную ЛИЦОМ к center, а не спиной к нему.
            var offset = rotation * new Vector3(0f, 0f, _distance);

            transform.position = center - offset;
            transform.rotation = rotation;
        }
    }
}
