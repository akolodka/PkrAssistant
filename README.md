# PkrAssistant

Веб-сервис подготовки отчётной документации для поверочных работ.

## Цель решения

(часть сущностей не реализована)

Система, обеспечивающая согласованное использование данных:

- сведения на средства измерений согласно ФГИС Аршин;
- сведения контрагентов;
- сведения поверителей;
- шаблоны документов, оформляемых в процессе поверки;
- архив выполненных работ.

 Пользователь решения выполняет поиск в системе, находит «МКГБ-01 зав. № 123, принадлежащий ООО "Ромашка"», запрашивает шаблон протокола поверки, который собирается из частей и содержит:

- дату подготовки документа;
- идентификационные данные на средство измерений согласно ФГИС Аршин;
- сведения о контрагенте;
- чек-лист подготовительных операций согласно методике поверки;
- индивидуальные расчётные блоки для определения метрологических характеристик;
- сведения о поверителе.

По выполнении работ пользователь загружает документы в архив системы.

## Стадия решения

Инженерный каркас и тестовый стенд:

- debug-эндпоинт /api/debug/excel-file,
- сервис сборки документов FakeProtocolAssemblyService регистрируется в DI через конфиг-флаг UseFakeAssembly,
- файловая заглушка TEMP/example.xlsx

Реализовано:

- слои и контракты, DI (доступ к БД, репозитории, заглушки);
- диагностические эндпоинты в окружении разработки, middleware/логирование;
- схема и репозитории для Verifier/ProtocolForm: EF Core + PostgreSQL, таблицы создаются миграциями;
приложение БД не использует: сборка идёт через заглушку, продуктовые эндпоинты не используют pgsql;
- тесты в областях: domain, app (частично), infrastructure;
- БД в docker (compose).

## Направление движения

- Сборка через ClosedXML на контракте IProtocolAssemblyService.
- Удаление FakeProtocolAssemblyService, конфиг-флага UseFakeAssembly и debug-эндпоинта.
- Продуктовый эндпоинт сборки из частей вместе с реальной сборкой.

## Архитектура

Домен-центрическое направление зависимостей:

- Domain независим.
- Application => Domain.
- Infrastructure => Application + Domain.
- Api: эндпоинты зависят от абстракций Application, зависимость от Infrastructure только в composition root (DependencyInjection).

## Как запустить

### 1. База данных

```powershell
docker compose up -d
```

### 2. Строка подключения

Локальная dev-строка берётся из appsettings.Development.json.
Prod-строка — из user-secrets или environment.

Для design-time фабрики (миграция в инфраструктурном слое) строка берётся из user-secrets или environment. Приоритет: environment > user-secrets.

Задать секрет для design-time фабрики:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=pkrassistant;Username=akolodka;Password=mystrongpassword123!" --project src/PkrAssistant.Infrastructure
```

Альтернатива -- задать переменную окружения:

```powershell
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5432;Database=pkrassistant;Username=akolodka;Password=mystrongpassword123!"
```

### 3. Миграции (при первом запуске)

Для работы требуется dotnet-ef:

```powershell
dotnet tool install --global dotnet-ef
```

Миграция:

```powershell
dotnet ef database update --project src/PkrAssistant.Infrastructure --startup-project src/PkrAssistant.Api
```

### 4. Запуск

```powershell
# Development
dotnet run --project src/PkrAssistant.Api

# Staging
dotnet run --project src/PkrAssistant.Api --launch-profile Staging
```

### 5. Быстрая проверка

В окружении Development GET /api/debug/excel-file => скачивается файл-заглушка (fixture).
В окружении Staging тот же маршрут недоступен.
