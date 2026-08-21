using System;
using ThreeDEducation.Models;

namespace ThreeDEducation.Core
{
    /// <summary>
    /// Централизованное состояние приложения (раздел 28 ТЗ): CurrentUser, CurrentObject, CurrentLayer,
    /// CurrentLesson, CurrentLessonStep, CameraState, TeacherMode. Другие системы подписываются на события,
    /// чтобы реагировать на изменения (UI-панели, камера, сохранение прогресса урока).
    /// </summary>
    public class AppState
    {
        private static readonly Lazy<AppState> LazyInstance = new Lazy<AppState>(() => new AppState());
        public static AppState Instance => LazyInstance.Value;

        private AppState()
        {
        }

        private UserDto _currentUser;
        public UserDto CurrentUser
        {
            get => _currentUser;
            set { _currentUser = value; UserChanged?.Invoke(value); }
        }

        private SearchResultDto _currentObject;
        public SearchResultDto CurrentObject
        {
            get => _currentObject;
            set { _currentObject = value; CurrentObjectChanged?.Invoke(value); }
        }

        private MapLayer _activeLayers = MapLayer.Countries | MapLayer.Borders;
        public MapLayer ActiveLayers
        {
            get => _activeLayers;
            set { _activeLayers = value; ActiveLayersChanged?.Invoke(value); }
        }

        private LessonDto _currentLesson;
        public LessonDto CurrentLesson
        {
            get => _currentLesson;
            set { _currentLesson = value; CurrentLessonChanged?.Invoke(value); }
        }

        private LessonStepDto _currentLessonStep;
        public LessonStepDto CurrentLessonStep
        {
            get => _currentLessonStep;
            set { _currentLessonStep = value; CurrentLessonStepChanged?.Invoke(value); }
        }

        private CameraState _cameraState;
        public CameraState CameraState
        {
            get => _cameraState;
            set { _cameraState = value; CameraStateChanged?.Invoke(value); }
        }

        private bool _teacherMode;
        public bool TeacherMode
        {
            get => _teacherMode;
            set { _teacherMode = value; TeacherModeChanged?.Invoke(value); }
        }

        public event Action<UserDto> UserChanged;
        public event Action<SearchResultDto> CurrentObjectChanged;
        public event Action<MapLayer> ActiveLayersChanged;
        public event Action<LessonDto> CurrentLessonChanged;
        public event Action<LessonStepDto> CurrentLessonStepChanged;
        public event Action<CameraState> CameraStateChanged;
        public event Action<bool> TeacherModeChanged;

        public bool HasLayer(MapLayer layer) => (_activeLayers & layer) != 0;

        public void ToggleLayer(MapLayer layer, bool enabled)
        {
            ActiveLayers = enabled ? _activeLayers | layer : _activeLayers & ~layer;
        }
    }
}
