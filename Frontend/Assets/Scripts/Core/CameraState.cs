namespace ThreeDEducation.Core
{
    /// <summary>Снимок состояния камеры (для AppState/сохранения шага урока).</summary>
    public struct CameraState
    {
        public double Latitude;
        public double Longitude;
        public float Zoom;

        public CameraState(double latitude, double longitude, float zoom)
        {
            Latitude = latitude;
            Longitude = longitude;
            Zoom = zoom;
        }
    }
}
