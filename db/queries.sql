-- Новые заявления первыми.
SELECT number, title, status, created_at
FROM statements
WHERE status = 'New'
ORDER BY created_at DESC;

-- Заявления вместе с названием станции или зоны.
SELECT s.number, s.title, l.name AS location_name, s.status
FROM statements AS s
JOIN locations AS l ON l.id = s.location_id
ORDER BY s.created_at DESC;

-- Количество заявлений по каждому статусу (seed показывает все четыре).
SELECT status, count(*) AS statement_count
FROM statements
GROUP BY status
ORDER BY status;

-- Проверка CHECK: команда должна завершиться ошибкой.
-- Запускайте отдельно, не включайте в seed и не продолжайте пакетный прогон после ошибки.
-- INSERT INTO statements (number, kind, title, location_id, description, status, created_by_user_id)
-- VALUES ('INVALID-STATUS', 'Found', 'Тестовый предмет', 1, 'Описание для проверки ограничения.', 'Done', 1);
