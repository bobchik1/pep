# Контракт API

Базовый адрес: `http://localhost:5000`. Главный ресурс — `statements`. Рабочая аутентификация — cookie-сессия; API не принимает `X-User-Id`. Логин создаёт HttpOnly cookie, а роль и ID пользователя сервер берёт из claims.

| Метод и путь | Кто вызывает | Тело | Ответы |
|---|---|---|---|
| `POST /api/auth/login` | Все | `login`, `password` | `200` и пользователь; `401` при неверной паре |
| `GET /api/auth/me` | Вошедший | — | `200`; `401` без сессии |
| `POST /api/auth/logout` | Вошедший | — | `204` |
| `GET /api/locations` | Любая роль | — | `200`, список станций/зон; `401` без входа |
| `GET /api/statements` | Любая роль | — | `200`, список; `401` без входа |
| `GET /api/statements/{id}` | Любая роль | — | `200`; `401`; `404` |
| `POST /api/statements` | `Applicant` | `kind`, `title`, `locationId`, `description` | `201`; `400`; `401`; `403` |
| `GET /api/users/assignees` | `Dispatcher` | — | `200`; `401`; `403` |
| `PATCH /api/statements/{id}/assignee` | `Dispatcher` | `assigneeUserId` | `200`; `400`; `401`; `403`; `404`; `409` |
| `PATCH /api/statements/{id}/status` | `DutyOfficer` | `status` | `200`; `400`; `401`; `403`; `404`; `409` |

## Вход

```http
POST /api/auth/login
Content-Type: application/json
```

```json
{
  "login": "passenger",
  "password": "учебный пароль"
}
```

При успехе сервер отдаёт профиль пользователя и ставит HttpOnly cookie. При ошибке он возвращает общий `401`, не уточняя, неверен логин или пароль.

## Создание заявления

```http
POST /api/statements
Content-Type: application/json
Cookie: found_bureau_session=...
```

```json
{
  "kind": "Found",
  "title": "Синий зонт",
  "locationId": 3,
  "description": "Найден на платформе после поездки в сторону Кремлёвской"
}
```

Клиент не передаёт `id`, `number`, начальный статус или автора. При успехе сервер возвращает `201 Created`, генерирует номер и сохраняет `status: "New"`, автора и `createdAt`.

```json
{
  "id": 17,
  "number": "FN-2026-0017",
  "kind": "Found",
  "title": "Синий зонт",
  "locationId": 3,
  "description": "Найден на платформе после поездки в сторону Кремлёвской",
  "status": "New",
  "createdAt": "2026-11-29T17:00:00Z",
  "createdByUserId": 1,
  "assigneeUserId": null
}
```

## Назначение и статусы

Дежурный приёмной назначает сотрудника отдельным запросом:

```http
PATCH /api/statements/17/assignee
Content-Type: application/json
Cookie: found_bureau_session=...
```

```json
{ "assigneeUserId": 3 }
```

Назначать можно только существующую заявку `New` и только пользователю с ролью `DutyOfficer`. После назначения статус остаётся `New`.

Назначенный сотрудник меняет статус отдельным запросом:

```http
PATCH /api/statements/17/status
Content-Type: application/json
Cookie: found_bureau_session=...
```

```json
{ "status": "InProgress" }
```

Разрешённые переходы: `New → InProgress`, `InProgress → Closed`, отмена в `Cancelled` до закрытия. Другой исполнитель получает `403`; недопустимый переход получает `409`.

Метод `DELETE` не предусмотрен: отмена — это переход статуса, запись остаётся в базе. Маршрут для создания не добавляется, действие задаётся HTTP-методом.
