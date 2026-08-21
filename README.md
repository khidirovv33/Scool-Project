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

### Что уже есть

- `Scripts/Camera/CameraController.cs` — Rotate/Zoom/Pan/Reset/FocusOnObject/FlyToLocation;
- `Scripts/Geography/CoordinateUtility.cs` — Lat/Lon ↔ позиция на сфере;
- `Scripts/API/ApiClient.cs` — обёртка над UnityWebRequest (GET/POST, JWT-заголовок);
- `Scripts/Services/ICountryService.cs`, `CountryService.cs`, `ISearchService.cs`, `SearchService.cs`;
- `Scripts/Models/CountryDto.cs`, `SearchResultDto.cs`, `PagedResult.cs`.

## Статус

- [x] Backend Phase 0–3 — Country/Continent/City, Mountain/River/Lake/Ocean/Sea, Search, Validation, Pagination, единый формат ошибок.
- [x] Backend Auth — JWT/Refresh Token, User/Role, register/login/refresh/logout, Users API, авторизация на всех mutation-эндпоинтах.
- [x] Backend Lessons — Lesson/LessonStep/Question/Answer, проверка владения (Teacher редактирует только свои уроки).
- [x] Backend Testing — 46 unit + integration тестов, все зелёные.
- [ ] Frontend Phase 1+ — требует установленный Unity Editor (не установлен на этой машине).
