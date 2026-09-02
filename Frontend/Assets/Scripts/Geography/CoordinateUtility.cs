using UnityEngine;

namespace ThreeDEducation.CameraControl
{
    /// <summary>Преобразование географических координат (Latitude/Longitude) в позицию на 3D-сфере и обратно.</summary>
    public static class CoordinateUtility
    {
        public static Vector3 LatLonToPosition(double latitude, double longitude, Vector3 center, float radius)
        {
            var latRad = (float)(latitude * Mathf.Deg2Rad);
            var lonRad = (float)(longitude * Mathf.Deg2Rad);

            var x = radius * Mathf.Cos(latRad) * Mathf.Cos(lonRad);
            var y = radius * Mathf.Sin(latRad);
            var z = radius * Mathf.Cos(latRad) * Mathf.Sin(lonRad);

            return center + new Vector3(x, y, z);
        }

        /// <returns>Vector2(x = latitude, y = longitude) в градусах.</returns>
        public static Vector2 PositionToLatLon(Vector3 position, Vector3 center, float radius)
        {
            var local = (position - center).normalized * radius;

            var latitude = Mathf.Asin(Mathf.Clamp(local.y / radius, -1f, 1f)) * Mathf.Rad2Deg;
            var longitude = Mathf.Atan2(local.z, local.x) * Mathf.Rad2Deg;

            return new Vector2(latitude, longitude);
        }
    }
}
