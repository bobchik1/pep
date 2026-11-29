# Бюро находок

Учебный проект по предмету «Разработка информационных систем и Web-приложений».

| Поле | Значение |
|---|---|
| Тема | №39 — Бюро находок (предметная область: Стол находок Казанского метрополитена) |
| Автор | Сайфуллин Дамир |
| Группа | ТРИС-3-23 |
| Стек | Vue 3 + Vite (JavaScript), ASP.NET Core, PostgreSQL (позже) |
| Статус темы | На проверке преподавателем |

## Лабораторные работы

- [Заявка на тему](docs/project-proposal.md)
- [Требования ЛР1](docs/lab-01-requirements.md)
- [Архитектура ЛР2](docs/architecture.md)
- [Модель данных ЛР2](docs/data-model.md)
- [Контракт API ЛР2](docs/api-contract.md)
- [Матрица требований ЛР2](docs/requirements-matrix.md)
- [Отчёт ЛР1](docs/reports/lab-01.md)
- [Отчёт ЛР2](docs/reports/lab-02.md)
- [Отчёт ЛР3](docs/reports/lab-03.md)
- [Отчёт ЛР4](docs/reports/lab-04.md)
- [Отчёт ЛР5](docs/reports/lab-05.md)
- [Отчёт ЛР6](docs/reports/lab-06.md)
- [Отчёт ЛР7](docs/reports/lab-07.md)
- [Отчёт ЛР8](docs/reports/lab-08.md)
- [Коллекция API для Postman](docs/api-collection/statements.postman_collection.json)

## Клиент

```bash
cd frontend
npm install
npm run dev
```

Откройте Vite, обычно `http://localhost:5173`. Клиент по умолчанию работает с учебным mock (`VITE_USE_MOCK=true`). Переключение на настоящий API и его адрес задаются в `frontend/.env`.

## Сервер

```bash
cd backend
dotnet restore
dotnet run
```

Сервер запускается на `http://localhost:5000`. Swagger UI: `http://localhost:5000/swagger`; проверка доступности: `/health`; сведения о приложении: `/info`.

Пока сервер хранит заявления только в памяти: после перезапуска они сбрасываются. Идентификатор пользователя для учебных запросов задаётся заголовком `X-User-Id` (`1` — пассажир, `2` или `3` — сотрудник). Это демонстрация разграничения действий, не полноценная аутентификация.
