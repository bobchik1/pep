INSERT INTO locations (id, name) VALUES
    (1, 'Станция «Кремлёвская» · платформа'),
    (2, 'Станция «Площадь Тукая» · вестибюль'),
    (3, 'Станция «Суконная слобода» · вагон');

-- Хэши заполнит сервер через ASP.NET PasswordHasher при первом запуске.
-- Пароли учётных записей остаются только в коде учебного стенда/README.
INSERT INTO app_users (id, login, display_name, role, password_hash) VALUES
    (1, 'passenger', 'Дамир · пассажир', 'Applicant', NULL),
    (2, 'dispatcher', 'Дежурный приёмной', 'Dispatcher', NULL),
    (3, 'officer', 'Сотрудник стола находок', 'DutyOfficer', NULL),
    (4, 'officer2', 'Второй сотрудник стола находок', 'DutyOfficer', NULL);

INSERT INTO statements
    (id, number, kind, title, location_id, description, status, created_at, created_by_user_id, assignee_user_id)
VALUES
    (1, 'FN-2026-0001', 'Found', 'Синий зонт', 1, 'Найден у входа на платформу после поездки.', 'New', now() - interval '3 days', 1, NULL),
    (2, 'FN-2026-0002', 'Lost', 'Чехол для очков', 2, 'Чёрный жёсткий чехол, возможно оставлен у турникетов.', 'InProgress', now() - interval '2 days', 1, 3),
    (3, 'FN-2026-0003', 'Found', 'Ключи с брелоком', 3, 'Связка из двух ключей с зелёным брелоком.', 'Closed', now() - interval '1 day', 1, 3),
    (4, 'FN-2026-0004', 'Lost', 'Перчатка', 1, 'Одна тёмная перчатка, потеряна по дороге домой.', 'Cancelled', now(), 1, NULL);

-- Так как при seed вставляются явные ID, синхронизируем последовательности.
SELECT setval(pg_get_serial_sequence('locations', 'id'), (SELECT max(id) FROM locations));
SELECT setval(pg_get_serial_sequence('app_users', 'id'), (SELECT max(id) FROM app_users));
SELECT setval(pg_get_serial_sequence('statements', 'id'), (SELECT max(id) FROM statements));
