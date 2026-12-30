# WorkFlow — управление сотрудниками

Веб-приложение для учёта сотрудников, отделов и должностей с ролевым доступом.
Администратор управляет кадровыми карточками и ролями, обычный сотрудник видит
только свой профиль и коллег.

Проект построен на **ASP.NET Core 10 Razor Pages** с разделением на слои
Domain / Application / Infrastructure / Presentation и PostgreSQL.

## Возможности

- Регистрация с ФИО, телефоном, датой рождения, email и паролем
  (отчество необязательно).
- Вход и выход, cookie-аутентификация, «запомнить меня».
- Роли `Admin` и `User`; новые пользователи по умолчанию получают `User`.
- Администрирование сотрудников в одном разделе:
  - единый список учётных записей и кадровых карточек;
  - поиск, фильтры по отделу, должности и статусу, сортировка, пагинация;
  - создание, редактирование и удаление сотрудников;
  - смена роли доступа;
  - смена пароля сотрудника администратором.
- Справочники отделов и должностей (CRUD).
- Профиль сотрудника и список коллег для обычных пользователей.
- Статистика: численность, статусы, найм по месяцам, распределение по
  отделам и должностям, средняя зарплата и фонд оплаты.
- Адаптивный интерфейс на Bootstrap 5, графики Chart.js, фирменные favicon
  и web app manifest.
- Светлая и тёмная темы с сохранением выбора в браузере.
- Серверная пагинация коллег и фильтр «только работающие».

## Стек

| Слой | Технологии |
| --- | --- |
| Backend | .NET 10, ASP.NET Core Razor Pages |
| Архитектура | CQRS-подобные команды и запросы, MediatR, FluentValidation |
| Данные | EF Core 8, PostgreSQL, Npgsql |
| Маппинг | AutoMapper 16.3 |
| Аутентификация | Cookie Authentication, `PasswordHasher<User>` |
| Frontend | Razor, Bootstrap 5, Chart.js, собственные CSS/JS |
| Логи | встроенный `ILogger` |

## Архитектура

```
Domain/          сущности User, Department, Position; константы и enum
Application/     команды, запросы, валидаторы, интерфейс IApplicationDbContext
Infrastructure/  EF Core DbContext, конфигурации, миграции
EmployeeManagement/
                 Razor Pages, middleware, DI, конфигурация, static assets
```

Запрос проходит через Razor Page → MediatR → валидатор → обработчик →
`ApplicationDbContext` → PostgreSQL. Ошибки валидации возвращаются на форму,
необработанные исключения централизованно обрабатывает
`GlobalExceptionMiddleware`.

Пользователь и сотрудник — одна сущность `User`. Кадровые поля nullable,
поэтому учётная запись может существовать без заполненной карточки.

## Роли и доступ

| Раздел | Admin | User |
| --- | --- | --- |
| Главная, профиль, коллеги | да | да |
| Сотрудники и доступы, отделы, должности | да | нет |
| Статистика и фонд оплаты | да | нет |

Защита реализована на уровне папок Razor Pages и атрибутов `[Authorize]`.
Cookie-аутентификация перепроверяет пользователя по БД при каждом запросе:
удалённая учётная запись теряет сессию, а изменения роли применяются сразу.
Нельзя удалить или понизить последнего администратора.

## Быстрый старт

### Требования

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)
- PostgreSQL 13 или новее
- `dotnet-ef`:

```bash
dotnet tool install --global dotnet-ef
```

### 1. Клонирование и восстановление пакетов

```bash
git clone <repository-url>
cd EmployeeManagement
dotnet restore EmployeeManagement/Presentation.csproj
```

### 2. База данных

Создайте пустую базу, например `EmployeeManagementDb`:

```bash
createdb -U postgres EmployeeManagementDb
```

### 3. Строка подключения

Не храните рабочие пароли в репозитории. Для локальной разработки используйте
user secrets:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Host=localhost;Port=5432;Database=EmployeeManagementDb;Username=postgres;Password=<password>" \
  --project EmployeeManagement
```

Альтернатива — переменная окружения:

```bash
export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=EmployeeManagementDb;Username=postgres;Password=<password>"
```

`appsettings.Development.json` не содержит реальные учётные данные.
Без настроенной строки приложение завершится с понятной ошибкой при старте.

### 4. Миграции

```bash
dotnet ef database update \
  --project Infrastructure \
  --startup-project EmployeeManagement \
  --context ApplicationDbContext
```

Миграция `MergeEmployeesIntoUsers` переносит данные из старой таблицы
`Employees` в `Users`, поэтому применять её нужно на резервной копии или после
бэкапа. Миграция `CleanupLegacyEmployeesAndAddConstraints` идемпотентно удаляет
остатки legacy-таблицы, добавляет check-constraint на `Role` и индексы по
`Status` и `(DepartmentId, Status)`.

### 5. Первый администратор

Первый зарегистрировавшийся пользователь **не** становится администратором.
Администратор создаётся из конфигурации при старте приложения:

```bash
dotnet user-secrets set "BootstrapAdmin:Email" "admin@example.com" --project EmployeeManagement
dotnet user-secrets set "BootstrapAdmin:Password" "ChangeMe123" --project EmployeeManagement
```

Или через переменные окружения:

```bash
export BootstrapAdmin__Email="admin@example.com"
export BootstrapAdmin__Password="ChangeMe123"
```

Пароль должен содержать минимум 8 символов. Если учётная запись уже
существует, ей будет назначена роль `Admin`, но существующий пароль не
перезаписывается. Пароль из конфигурации используется только при создании
нового пользователя или если у существующего пустой `PasswordHash`.

### 6. Запуск

```bash
dotnet run --project EmployeeManagement
```

Приложение откроется на `http://localhost:5187` (профиль `http` в
`launchSettings.json`). HTTPS-профиль: `https://localhost:7295`.

## Конфигурация

| Ключ | Назначение |
| --- | --- |
| `ConnectionStrings:DefaultConnection` | строка подключения к PostgreSQL, обязательна |
| `BootstrapAdmin:Email` | email администратора, создаваемого при старте |
| `BootstrapAdmin:Password` | пароль нового bootstrap-администратора |
| `Logging:LogLevel:*` | уровни логирования ASP.NET Core |

Приоритет источников стандартный для .NET: `appsettings.json` →
`appsettings.{Environment}.json` → user secrets → переменные окружения.

## Безопасность

Что реализовано:

- пароли хранятся только как хеш `PasswordHasher<User>`;
- cookie: `HttpOnly`, `SameSite=Lax`, в production — `Secure`;
- сессия перепроверяется по БД при каждом запросе, role/email claims обновляются;
- после пяти неверных паролей аккаунт временно блокируется на 15 минут;
- формы защищены antiforgery-токенами Razor Pages;
- ограничение попыток входа и регистрации: 10 запросов в минуту на IP;
- защита от open redirect через `Url.IsLocalUrl`;
- запрет удаления/понижения последнего администратора;
- security headers: CSP, `X-Content-Type-Options`, `X-Frame-Options`,
  `Referrer-Policy`, `Permissions-Policy`;
- HSTS в production;
- AutoMapper обновлён до 16.3.0 из-за CVE-2026-128081 и CVE-2026-128082
  (неконтролируемая рекурсия);
- публичная регистрация больше не выдаёт права администратора.

Ограничения, которые стоит учесть перед production:

- нет подтверждения email, восстановления пароля и двухфакторной аутентификации;
- нет журнала аудита действий администраторов;
- rate limiting привязан к IP и не заменяет account lockout;
- CSP разрешает inline-скрипты из-за встроенного скрипта статистики;
- миграции применяются автоматически при старте только если используется
  реляционная база данных; для миграций с разъединением legacy-данных
  всё равно рекомендуется заранее сделать резервную копию.

Для production обязательно задайте сильные пароли, используйте HTTPS,
ограничьте доступ к БД и не коммитьте реальные секреты.

## Структура проекта

```
Domain/
  Constants/UserRoles.cs
  Entities/User.cs, Department.cs, Position.cs
  Enums/EmployeeStatus.cs

Application/
  Common/Behaviors/ValidationBehavior.cs
  Features/Auth/                  вход и регистрация
  Features/Users/Management/      сотрудники, профиль, коллеги
  Features/Departments/           отделы
  Features/Positions/             должности
  Features/Statistics/            статистика
  Interfaces/IApplicationDbContext.cs

Infrastructure/
  Configurations/                 EF Core-конфигурации
  Contexts/ApplicationDbContext.cs
  Contexts/Migrations/            миграции PostgreSQL

EmployeeManagement/
  Pages/                          Razor Pages
  Extensions/                     DI: auth, rate limiting
  Middleware/                     обработка ошибок, security headers
  Services/                       прогрев БД, bootstrap-администратор
  wwwroot/                        CSS, JS, favicon (Bootstrap и Chart.js — CDN с SRI)

Tests/
  IntegrationTestFactory.cs       WebApplicationFactory + in-memory EF
  *Tests.cs                       инварианты, страницы, rate limiting

.github/workflows/ci.yml          restore, format, build, test
```

## Основные маршруты

| Маршрут | Доступ | Назначение |
| --- | --- | --- |
| `/` | все | главная / рабочее пространство |
| `/Account/Login`, `/Account/Register` | анонимно | вход и регистрация |
| `/Profile` | авторизованные | свой профиль |
| `/Colleagues` | авторизованные | коллеги |
| `/Admin/Users` | Admin | сотрудники и доступы |
| `/Departments` | Admin | отделы |
| `/Positions` | Admin | должности |
| `/Statistics` | Admin | статистика |

## Полезные команды

```bash
# Сборка
dotnet build EmployeeManagement/Presentation.csproj

# Запуск
dotnet run --project EmployeeManagement

# Новая миграция
dotnet ef migrations add <Name> \
  --project Infrastructure \
  --startup-project EmployeeManagement \
  --context ApplicationDbContext

# Применить миграции
dotnet ef database update \
  --project Infrastructure \
  --startup-project EmployeeManagement \
  --context ApplicationDbContext

# Проверить уязвимые пакеты
dotnet list EmployeeManagement/Presentation.csproj package --vulnerable --include-transitive
```

## Тестирование

В репозитории есть проект `Tests` на xUnit. Интеграционные тесты поднимают
приложение через `WebApplicationFactory` и используют in-memory провайдер EF,
поэтому отдельная PostgreSQL для них не нужна. Покрыты инварианты:

- нельзя удалить или понизить последнего администратора;
- email уникален при регистрации, создании и редактировании;
- rate limiting для `/Account/Login` возвращает `429`;
- страницы входа, регистрации и админ-раздела отвечают ожидаемым образом.

```bash
dotnet test Tests/Tests.csproj
```

CI в `.github/workflows/ci.yml` выполняет `dotnet restore`, проверку
`dotnet format --verify-no-changes`, сборку и тесты.

## Лицензия

Лицензия в репозитории не указана.
