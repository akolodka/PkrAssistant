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
- FakeProtocolAssemblyService регистрируется в DI через конфиг-флаг UseFakeAssembly,
- fixture TEMP/example.xlsx

Реализовано:

- слои и контракты, DI с конфиг-вилкой;
- гейтинг диагностики, middleware/логирование;
- схема и репозитории для Verifier/ProtocolForm: EF Core + PostgreSQL, миграции задают таблицы;
продуктовый поток подключения к БД — в плане;
- домен-тесты, app/infra — каркас;
- docker.

## Направление движения

- Реальная сборка через ClosedXML на контракте IProtocolAssemblyService.
- Триггер снятия стенда: реальная сборка валидирована на тестовых частях →
  удаление FakeProtocolAssemblyService, конфиг-вилки и debug-эндпоинта.
- Продуктовый эндпоинт сборки из частей вместе с реальной сборкой.

## Архитектура

- Domain независим.
- Application → Domain.
- Infrastructure → Application + Domain (реализует контракты Application).
- Api → Application + Infrastructure, знание Infrastructure допустимо только в composition root (Program/AddInfrastructure); эндпоинты зависят от абстракций Application.
- DIP (подмена реализации = смена регистрации).

## Как запустить

### 1. База данных

```powershell
docker compose up -d
```

### 2. Строка подключения

Локальная dev-строка — в appsettings.Development.json; реальные/общие/prod — через user-secrets/env; design-time фабрика читает user-secrets как override.

```powershell
# параметры локальной БД — в compose.yaml
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<строка из compose>" --project src/PkrAssistant.Infrastructure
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

Примечание: design-time фабрика читает user-secrets.

### 4. Запуск

```powershell
# Development
dotnet run --project src/PkrAssistant.Api

# Staging
dotnet run --project src/PkrAssistant.Api --launch-profile Staging
```

### 5. Быстрая проверка

Development: GET /api/debug/excel-file → скачивается xlsx (стенд).

Staging: тот же маршрут → 404 (гейт).
