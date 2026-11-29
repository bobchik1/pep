# ЛР2 — Модель данных

## Единый словарь

| Термин курса | Термин проекта |
|---|---|
| Ticket | Statement — заявление |
| Site | Location — станция или зона метро |
| User | Заявитель или дежурный бюро |

Во всех документах и будущем API используется `statements`, не смешивая его с `requests` или `tickets`.

## ER-диаграмма

```mermaid
erDiagram
    LOCATION ||--o{ STATEMENT : "указано место"
    APP_USER ||--o{ STATEMENT : "создаёт"
    APP_USER o|--o{ STATEMENT : "назначен на"

    LOCATION {
        int id PK
        string name
    }
    APP_USER {
        int id PK
        string login UK
        string displayName
        string role "Applicant / Dispatcher / DutyOfficer"
        string passwordHash "stored hash"
    }
    STATEMENT {
        int id PK
        string number UK
        string kind
        string title
        string description
        string status
        datetime createdAt
        int locationId FK
        datetime createdAt
        int createdByUserId FK
        int assigneeUserId FK "nullable"
    }
```

### Поля и ключи

- `Statement.id` — машинный первичный ключ (PK); `Statement.number` — отдельный уникальный номер, удобный человеку.
- `Statement.locationId` — обязательный внешний ключ (FK) на `Location.id`; справочник содержит станции метро и зоны вроде платформы или вестибюля.
- `Statement.createdByUserId` — обязательный FK на автора `AppUser.id`.
- `Statement.assigneeUserId` — nullable FK на назначенного исполнителя; при регистрации назначения ещё нет.
- `status` ограничен кодами `New`, `InProgress`, `Closed`, `Cancelled`.
- `kind` ограничен кодами `Found` и `Lost`.
- `Statement.createdAt` записывается в UTC и используется для сортировки списка.
- `AppUser.passwordHash` хранит результат ASP.NET Identity `PasswordHasher`, исходный пароль не сохраняется.

Связи: одна локация относится к многим заявлениям; один пользователь создаёт много заявлений; один пользователь может быть назначен на много заявлений. Роли хранятся значением `role`: `Applicant`, `Dispatcher` или `DutyOfficer`. Гость — не строка в БД, а пользователь без действующей сессии.

## Проверка 3НФ

В `Location` хранится название станции вместе с зоной, а в `Statement` — только `locationId`. Поэтому название места не повторяется в каждом заявлении. Атрибуты заявления зависят от его ключа `id`, а не от других неключевых полей. Данные пользователя также хранятся один раз в `AppUser`; заявление содержит ссылки `createdByUserId` и `assigneeUserId`. Дублирования справочных названий в заявлении нет — модель соответствует учебной проверке 3НФ.
