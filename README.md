# Бюро находок

Учебный проект по предмету «Разработка информационных систем». Тема №39 — бюро находок; предметная область — Стол находок Казанского метрополитена.

| Поле | Значение |
|---|---|
| Автор | Сайфуллин Дамир Робертович|
| Группа | ТРИС-3-23 |
| Клиент | Vue 3.5.46, Vite 6.4.6, Node.js 26.12.0 |
| Сервер | ASP.NET Core Web API, .NET SDK 10.0.402, EF Core 10, Npgsql 10 |
| База данных | PostgreSQL 18.6 |

## Материалы лабораторных

- [Заявка на тему](docs/project-proposal.md), [требования ЛР1](docs/lab-01-requirements.md)
- [Архитектура ЛР2](docs/architecture.md), [модель данных](docs/data-model.md), [контракт API](docs/api-contract.md), [матрица требований](docs/requirements-matrix.md)
- [Отчёт ЛР1](docs/reports/lab-01.md) · [ЛР2](docs/reports/lab-02.md) · [ЛР3](docs/reports/lab-03.md) · [ЛР4](docs/reports/lab-04.md)
- [Отчёт ЛР5](docs/reports/lab-05.md) · [ЛР6](docs/reports/lab-06.md) · [ЛР7](docs/reports/lab-07.md) · [ЛР8](docs/reports/lab-08.md)
- [Отчёт ЛР9](docs/reports/lab-09.md) · [ЛР10](docs/reports/lab-10.md) · [ЛР11](docs/reports/lab-11.md) · [ЛР12](docs/reports/lab-12.md)
- [Отчёт ЛР13](docs/reports/lab-13.md), [предзащита](docs/predefense-check.md), [курсовая записка](docs/kursovaya-zapiska.md)
- [Матрица ролей](docs/role-matrix.md), [проверка приёмки](docs/acceptance-check.md), [известные ограничения и дефекты](docs/known-defects.md)
- [Коллекция запросов Postman](docs/api-collection/statements.postman_collection.json)

## Быстрый запуск

Нужны Node.js, .NET 10 SDK и PostgreSQL. Базу можно создать один раз:

```bash
createdb ris_lost_found
```

В `backend` сохраните строку подключения локально через User Secrets. Подставьте пользователя и пароль PostgreSQL на своей машине:

```bash
cd backend
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=ris_lost_found;Username=ВАШ_ПОЛЬЗОВАТЕЛЬ;Password=ВАШ_ПАРОЛЬ"
dotnet ef database update
dotnet run
```

Если локальный PostgreSQL принимает подключение без пароля, параметр `Password` можно убрать. Секреты не добавляйте в Git. API запускается на `http://localhost:5000`; Swagger доступен по `/swagger`, проверочные маршруты — `/health` и `/info`.

В отдельном терминале запустите клиент:

```bash
cd frontend
npm install
npm run dev
```

Vite обычно доступен на `http://localhost:5173`. Файл `.env.example` содержит mock-настройки. Для работы с сервером скопируйте его в `.env`, задайте `VITE_USE_MOCK=false` и `VITE_API_BASE_URL=http://localhost:5000`, затем перезапустите Vite.

На тестовой машине macOS порт 5000 занят системным процессом. Для проверки здесь API запускался командой `ASPNETCORE_ENVIRONMENT=Development dotnet run --no-launch-profile --urls http://localhost:5001`, а в `.env` указывался `VITE_API_BASE_URL=http://127.0.0.1:5001`. В обычной среде оставляйте порт 5000 как в методичке и профиле запуска.

При первом запуске API применяет миграции, добавляет справочник мест и создаёт учебные учётные записи. Основной API и UI при этом работают с одной PostgreSQL базой. Для лабораторной ЛР9 SQL-файлы можно отдельно выполнить через `psql` в пустой учебной базе; `schema.sql` удаляет только таблицы этого проекта в выбранной базе.

## Учебные аккаунты

Эти пароли предназначены только для локального стенда:

| Роль | Логин | Пароль |
|---|---|---|
| Пассажир (`Applicant`) | `passenger` | `found-pass-2026` |
| Дежурный приёмной (`Dispatcher`) | `dispatcher` | `found-dispatch-2026` |
| Исполнитель (`DutyOfficer`) | `officer` | `found-officer-2026` |
| Второй исполнитель | `officer2` | `found-officer-2-2026` |

Пароли в таблице не хранятся: при первом запуске создаются хэши ASP.NET Identity `PasswordHasher`. Гость не получает сессию; права API перечислены в [матрице ролей](docs/role-matrix.md).

## SQL для ЛР9

Скрипт `db/schema.sql` создаёт таблицы `locations`, `app_users`, `statements`, внешние ключи, ограничения и индексы. `db/seed.sql` добавляет места, учётные записи и по одной заявке с каждым из четырёх статусов. `db/queries.sql` содержит фильтр с сортировкой, `JOIN`, группировку и пример проверки `CHECK`.

```bash
createdb ris_lost_found_sql
psql -d ris_lost_found_sql -f db/schema.sql
psql -d ris_lost_found_sql -f db/seed.sql
psql -d ris_lost_found_sql -f db/queries.sql
```

SQL-проверку запускайте в отдельной базе `ris_lost_found_sql`: `schema.sql` пересоздаёт учебные таблицы и миграции EF в этой базе. Для API используется своя `ris_lost_found`; её обновляет EF. Не запускайте SQL-скрипт и миграции в одной базе подряд.

## Проверка сквозного сценария

Пошаговая последовательность с фиксацией одного `id` в интерфейсе, ответе API и SQL приведена в [acceptance-check.md](docs/acceptance-check.md). Все данные пока остаются в локальной учебной БД, физической проверки найденных вещей нет.
