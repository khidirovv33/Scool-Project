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
├── 3DEducation.API             — контроллеры, Program.cs, Swagger, Serilog
├── 3DEducation.Application     — Commands/Queries/DTO/Validators (пока пусто, Phase 1+)
├── 3DEducation.Domain          — сущности (пока пусто, Phase 1+)
└── 3DEducation.Infrastructure  — AppDbContext, EF Core, PostgreSQL
```

### Запуск backend

1. Установить PostgreSQL, создать базу `ThreeDEducationDb`.
2. Задать пароль локально (не в git):
   ```bash
   cd Backend/src/3DEducation.API
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=ThreeDEducationDb;Username=postgres;Password=ВАШ_ПАРОЛЬ"
   ```
3. Запуск:
   ```bash
   cd Backend
   dotnet run --project src/3DEducation.API
   ```
   Swagger UI: `https://localhost:{port}/swagger`

Сущностей и миграций пока нет — это Phase 1 (Country/Continent/City) по ТЗ.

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

### Что уже есть

- `Scripts/Camera/CameraController.cs` — Rotate/Zoom/Pan/Reset/FocusOnObject/FlyToLocation;
- `Scripts/Geography/CoordinateUtility.cs` — Lat/Lon ↔ позиция на сфере;
- `Scripts/API/ApiClient.cs` — обёртка над UnityWebRequest (GET/POST, JWT-заголовок);
- `Scripts/Services/ICountryService.cs`, `CountryService.cs`;
- `Scripts/Models/CountryDto.cs`.

## Статус

- [x] Phase 0 — структура backend и frontend, PostgreSQL/EF Core/Swagger/Serilog подключены.
- [ ] Phase 1 — 3D Prototype (Земля, камера, Countries/Cities API).
