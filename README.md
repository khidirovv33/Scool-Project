# 3D Education

Интерактивная образовательная система для учителей: объяснение материала через интерактивные 3D-модели.
Первый модуль — география (интерактивная 3D Земля). Полное ТЗ — см. `3D_Education_TZ.md` (не в репозитории).

## Структура

```text
Backend/    ASP.NET Core Web API, Clean Architecture, PostgreSQL
Frontend/   Unity + C# (3D-клиент)
```

## Backend

Clean Architecture: `API → Application → Domain`, `Infrastructure → Application → Domain`.

```text
Backend/src/
├── 3DEducation.API             — контроллеры, Program.cs, Swagger, Serilog, JWT
├── 3DEducation.Application     — Commands/Queries/DTO/Validators по фичам
├── 3DEducation.Domain          — сущности, enum'ы, константы ролей
└── 3DEducation.Infrastructure  — AppDbContext, EF Core, PostgreSQL, JWT/хеширование паролей

Backend/tests/
├── 3DEducation.Application.UnitTests  — валидаторы и handlers (EF Core InMemory)
└── 3DEducation.API.IntegrationTests   — полный HTTP-цикл (WebApplicationFactory + InMemory)
```

### Запуск backend

1. Установить PostgreSQL, создать базу `ThreeDEducationDb`.
2. Задать пароль локально (не в git):
   ```bash
   cd Backend/src/3DEducation.API
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=ThreeDEducationDb;Username=postgres;Password=ВАШ_ПАРОЛЬ"
   ```
   JWT-секрет уже сгенерирован и лежит в user-secrets этой машины; на новой машине сгенерируйте свой:
   ```bash
   dotnet user-secrets set "Jwt:SecretKey" "<случайная строка ≥32 байт>"
   ```
3. Запуск:
   ```bash
   cd Backend
   dotnet run --project src/3DEducation.API
   ```
   Swagger UI: `https://localhost:{port}/swagger` (кнопка Authorize принимает `Bearer <accessToken>`)

При старте в Development автоматически накатываются миграции и сеется тестовый набор (раздел 81 ТЗ):
Asia + 6 стран (Tajikistan, Uzbekistan, Kazakhstan, Kyrgyzstan, Afghanistan, China), 5 городов,
Pamir + Hissar Range, роли Admin/Teacher/Student, урок «Горы Таджикистана» с 2 шагами.

**Тестовые аккаунты** (пароль у обоих `Password123!`):
- `admin@example.com` — роль Admin
- `teacher@example.com` — роль Teacher, владелец сидового урока

### Тесты

```bash
cd Backend
dotnet test
```

46 тестов (30 unit + 16 integration), оба проекта используют EF Core InMemory — Postgres не требуется.

## Frontend (Unity)

Готова только структура папок и базовые C#-скрипты (`Frontend/Assets/Scripts`) — сам Unity-проект нужно создать в редакторе:

1. Установить Unity Hub + Unity Editor (LTS).
2. В Unity Hub: New Project → 3D (URP или Built-in) → путь: эта папка `Frontend/`.
   (Unity сам создаст `ProjectSettings/`, `Packages/`, дополнит `Assets/` — уже существующие `Scripts/`, `Scenes/` и т.д. не пострадают.)
3. Через Package Manager добавить:
   - `Newtonsoft Json` (`com.unity.nuget.newtonsoft-json`) — используется в `ApiClient`;
   - `Input System` (по ТЗ, миграция с legacy Input — отдельная задача);
   - `TextMeshPro`.
4. Создать сцены `MainScene`, `EarthScene`, `LessonScene` в соответствующих папках `Assets/Scenes/`.
5. Создать пустой GameObject (например, "GameManager"), повесить на него `Core/Bootstrap.cs`, проставить
   в инспекторе ссылки на `ObjectSelector`, `InformationPanelController`, `SearchPanelController` и адрес
   backend API — он сам создаст `ApiClient` и все сервисы в `Awake()`.

### Что уже есть (весь Assets/Scripts — только код, не проверялся в редакторе)

- `Camera/CameraController.cs` — Rotate/Zoom/Pan/Reset/FocusOnObject/FlyToLocation;
- `Geography/CoordinateUtility.cs` — Lat/Lon ↔ позиция на сфере;
- `Geography/GeoObjectMarker.cs` — маркер объекта на сфере (Id + Type для raycast-выбора);
- `Geography/ObjectSelector.cs` — Mouse/Touch → Raycast → Object ID (раздел 14 ТЗ);
- `Core/AppState.cs` — централизованное состояние (CurrentUser/CurrentObject/ActiveLayers/CurrentLesson/
  CurrentLessonStep/CameraState/TeacherMode, раздел 28 ТЗ), `MapLayer` (флаги слоёв), `CameraState`;
- `API/ApiClient.cs` — обёртка над UnityWebRequest (GET/POST/PUT/DELETE, JWT-заголовок);
- `Services/` — `AuthService` (register/login/refresh/logout + `TokenStore` на PlayerPrefs),
  `CountryService`, `CityService`, `MountainService`, `RiverService`, `LakeService`, `OceanService`,
  `SeaService`, `SearchService`, `LessonService`, `QuestionService`, `GeoObjectResolver` (сводит любой
  DTO геообъекта к единому `GeoObjectDetails` для Information Panel);
- `UI/InformationPanelController.cs` — раздел 15 ТЗ (название/статистика/описание/"Перейти");
- `UI/SearchPanelController.cs`, `SearchResultItem.cs` — раздел 16 ТЗ (Search → Result → FlyTo → Info Panel);
- `UI/LayersPanelController.cs` — раздел 17 ТЗ (чекбоксы слоёв → `AppState.ToggleLayer`);
- `Earth/DayNightController.cs` — раздел 19 ТЗ, минимальная версия (ручное переключение День/Ночь);
- `Core/Bootstrap.cs` — composition root: создаёт `ApiClient`/сервисы и связывает их с контроллерами сцены;
- `Models/` — DTO под все backend-эндпоинты (Country/City/Mountain/River/Lake/Ocean/Sea/Auth/User/Lesson/
  LessonStep/Question/Answer/SearchResult/PagedResult/GeoObjectDetails).

Чего ещё нет: Teacher Mode (рисование/аннотации), Lesson Player UI, Terrain, реальный рендер слоёв на карте
(enum `MapLayer` и панель есть, применения к 3D-объектам сцены — нет) — всё это требует реальной сцены в
Unity Editor.

## Статус

- [x] Backend — весь MVP (P0) + почти весь P1: Country/City/Mountain/River/Lake/Ocean/Sea, Search,
  Validation, Pagination, единый формат ошибок, JWT Auth, Lessons/Questions с проверкой владения,
  46 тестов (unit + integration), все зелёные.
- [x] Frontend — сервисный слой на C# под весь backend API (Auth, все геообъекты, Search, Lessons,
  Questions), централизованное состояние (AppState), выбор объекта по Raycast, Information Panel и
  Search Panel controllers. Код не проверялся в реальном Unity — редактор не установлен на этой машине.
- [ ] Frontend: 3D Земля, сцены, Teacher Mode, Lesson Player, слои/Day-Night/Terrain — требуют Unity Editor.
