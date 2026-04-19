-- Тестовые данные (не менее 10 записей в ключевых таблицах где требуется задание)
-- SHA256("Admin123!") = 3eb3fe66b31e3b4d10fa70b5cad49c7112294af6ae4e476a1c405155d45aa121
-- Пароль для всех демо-пользователей: Admin123!

INSERT INTO collections (id, name, description) VALUES
    (1, 'Аниме', 'Коллекция в стиле аниме'),
    (2, 'Новый год', 'Праздничные образы'),
    (3, 'Хэллоуин', 'Тематика Хэллоуин'),
    (4, 'Киберпанк', 'Неон и киберстиль'),
    (5, 'Нуар', 'Тёмная эстетика');

SELECT setval(pg_get_serial_sequence('collections', 'id'), (SELECT MAX(id) FROM collections));

INSERT INTO users (id, email, password_hash, full_name, role, balance) VALUES
    (1, 'admin@matye.local', '3eb3fe66b31e3b4d10fa70b5cad49c7112294af6ae4e476a1c405155d45aa121', 'Администратор Системы', 'Administrator', 0),
    (2, 'mod@matye.local', '3eb3fe66b31e3b4d10fa70b5cad49c7112294af6ae4e476a1c405155d45aa121', 'Модератор Иванова', 'Moderator', 0),
    (3, 'master1@matye.local', '3eb3fe66b31e3b4d10fa70b5cad49c7112294af6ae4e476a1c405155d45aa121', 'Мастер Петров', 'Master', 0),
    (4, 'master2@matye.local', '3eb3fe66b31e3b4d10fa70b5cad49c7112294af6ae4e476a1c405155d45aa121', 'Мастер Сидорова', 'Master', 0),
    (5, 'client1@matye.local', '3eb3fe66b31e3b4d10fa70b5cad49c7112294af6ae4e476a1c405155d45aa121', 'Клиент Алексеев', 'Client', 1500.00),
    (6, 'client2@matye.local', '3eb3fe66b31e3b4d10fa70b5cad49c7112294af6ae4e476a1c405155d45aa121', 'Клиент Борисова', 'Client', 800.50),
    (7, 'client3@matye.local', '3eb3fe66b31e3b4d10fa70b5cad49c7112294af6ae4e476a1c405155d45aa121', 'Клиент Волков', 'Client', 0),
    (8, 'client4@matye.local', '3eb3fe66b31e3b4d10fa70b5cad49c7112294af6ae4e476a1c405155d45aa121', 'Клиент Громова', 'Client', 3200.00),
    (9, 'client5@matye.local', '3eb3fe66b31e3b4d10fa70b5cad49c7112294af6ae4e476a1c405155d4a5aa121', 'Клиент Дмитриев', 'Client', 450.00),
    (10, 'client6@matye.local', '3eb3fe66b31e3b4d10fa70b5cad49c7112294af6ae4e476a1c405155d45aa121', 'Клиент Егорова', 'Client', 120.00),
    (11, 'client7@matye.local', '3eb3fe66b31e3b4d10fa70b5cad49c7112294af6ae4e476a1c405155d45aa121', 'Клиент Жуков', 'Client', 999.99);

SELECT setval(pg_get_serial_sequence('users', 'id'), (SELECT MAX(id) FROM users));

INSERT INTO masters (id, user_id, bio, qualification_level) VALUES
    (1, 3, 'Специализация: аниме и косплей', 3),
    (2, 4, 'Специализация: праздники и визаж', 2);

SELECT setval(pg_get_serial_sequence('masters', 'id'), (SELECT MAX(id) FROM masters));

INSERT INTO services (id, name, description, collection_id, price, duration_minutes, is_holiday_related, is_cosplay_related, last_modified_at) VALUES
    (1, 'Косплей персонажа', 'Полный образ персонажа', 1, 8500.00, 180, FALSE, TRUE, NOW() - INTERVAL '5 days'),
    (2, 'Макияж аниме-стиль', 'Яркий стилизованный макияж', 1, 2500.00, 90, FALSE, FALSE, NOW() - INTERVAL '2 days'),
    (3, 'Новогодний образ', 'Образ Деда Мороза/Снегурочки', 2, 4200.00, 120, TRUE, FALSE, NOW() - INTERVAL '1 day'),
    (4, 'Ёлка и грим', 'Тематический грим к празднику', 2, 1800.00, 60, TRUE, FALSE, NOW()),
    (5, 'Хэллоуин лук', 'Грим и костюм на Хэллоуин', 3, 3100.00, 100, TRUE, TRUE, NOW() - INTERVAL '10 days'),
    (6, 'Кибер-неон', 'Неоновый макияж и аксессуары', 4, 2900.00, 75, FALSE, FALSE, NOW() - INTERVAL '3 hours'),
    (7, 'Нуар фотосессия', 'Стилизация под фильм нуар', 5, 5000.00, 150, FALSE, FALSE, NOW() - INTERVAL '7 days'),
    (8, 'Кастомизация парика', 'Подгонка и укладка парика', 1, 1500.00, 45, FALSE, TRUE, NOW() - INTERVAL '30 minutes'),
    (9, 'Рождественский венок', 'Аксессуар и лёгкий макияж', 2, 1200.00, 50, TRUE, FALSE, NOW() - INTERVAL '1 hour'),
    (10, 'Кибер-импланты грим', 'Имитация имплантов', 4, 3600.00, 110, FALSE, FALSE, NOW() - INTERVAL '4 days'),
    (11, 'Нуар губы и взгляд', 'Акцент на губы и глаза', 5, 2200.00, 70, FALSE, FALSE, NOW() - INTERVAL '2 hours'),
    (12, 'Детский новогодний', 'Образ для ребёнка', 2, 2000.00, 55, TRUE, FALSE, NOW() - INTERVAL '6 days');

SELECT setval(pg_get_serial_sequence('services', 'id'), (SELECT MAX(id) FROM services));

INSERT INTO master_services (master_id, service_id) VALUES
    (1, 1), (1, 2), (1, 8),
    (2, 3), (2, 4), (2, 5), (2, 9), (2, 12);

INSERT INTO appointments (client_id, master_id, service_id, scheduled_at, queue_number, status) VALUES
    (5, 1, 1, NOW() + INTERVAL '2 days', 1, 'Confirmed'),
    (6, 2, 3, NOW() + INTERVAL '3 days', 2, 'Pending'),
    (7, 1, 2, NOW() + INTERVAL '1 day', 3, 'Confirmed'),
    (8, 2, 5, NOW() + INTERVAL '5 days', 1, 'Pending'),
    (9, 2, 4, NOW() + INTERVAL '10 days', 4, 'Cancelled'),
    (10, 1, 8, NOW() - INTERVAL '1 day', 10, 'Completed'),
    (5, 2, 9, NOW() + INTERVAL '7 days', 5, 'Confirmed'),
    (6, 1, 1, NOW() + INTERVAL '14 days', 2, 'Pending'),
    (7, 2, 12, NOW() + INTERVAL '20 days', 6, 'Pending'),
    (11, 1, 2, NOW() + INTERVAL '4 days', 7, 'Confirmed'),
    (8, 2, 6, NOW() + INTERVAL '8 days', 8, 'Pending');

INSERT INTO reviews (author_id, master_id, service_id, rating, comment) VALUES
    (5, 1, 1, 5, 'Отличный косплей, всё в срок'),
    (6, 2, 3, 4, 'Классный новогодний образ'),
    (7, 1, 2, 5, NULL),
    (8, NULL, 6, 5, 'Киберпанк огонь'),
    (9, 2, 5, 3, 'Долго ждали, но результат ок'),
    (10, 1, 8, 4, 'Парик сел идеально'),
    (5, 2, 9, 5, 'Дети в восторге'),
    (6, NULL, 7, 4, 'Фотосессия супер'),
    (7, 2, 4, 5, NULL),
    (8, 1, 1, 5, 'Рекомендую мастера');
