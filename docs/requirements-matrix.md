# ЛР2 — Матрица трассировки требований

| Требование / критерий ЛР1 | Сущность и поля | Запрос | Проверяемый результат |
|---|---|---|---|
| ФТ-01, критерий 1: заявитель создаёт заявление | `Statement.kind`, `title`, `locationId`, `description`, `id`, `number`, `status`, `createdByUserId` | `POST /api/statements` | Ответ `201`; новая запись имеет `New`, уникальные `id` и `number`, автора и пустого исполнителя. |
| ФТ-06–07, критерий 2: дежурный назначает исполнителя отдельно | `Statement.assigneeUserId`, `AppUser.role = Dispatcher` | `PATCH /api/statements/{id}/assignee` | Исполнитель сохранён, `status` остаётся `New`. |
| ФТ-08, критерий 3: назначенный дежурный берёт свою запись в работу | `Statement.status`, `Statement.assigneeUserId` | `PATCH /api/statements/{id}/status` | У назначенного `New → InProgress`; запрос другого пользователя отклоняется без изменения записи. |

Дополнительно: `Location.id` поддерживает ссылку `locationId`; `GET /api/statements` и `GET /api/statements/{id}` обеспечивают чтение списка и отдельной записи. Поля `title`, `locationId` и `description` согласованы с формой клиента.
