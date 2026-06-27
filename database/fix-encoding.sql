-- Исправление кириллицы после импорта без UTF-8

UPDATE statuses SET statusname = 'Активен' WHERE statusid = 1;
UPDATE statuses SET statusname = 'В отпуске' WHERE statusid = 2;
UPDATE statuses SET statusname = 'Уволен' WHERE statusid = 3;

UPDATE specialties SET specialtyname = 'Программирование' WHERE specialtyid = 1;
UPDATE specialties SET specialtyname = 'Математика' WHERE specialtyid = 2;
UPDATE specialties SET specialtyname = 'Физика' WHERE specialtyid = 3;

UPDATE employees SET lastname = 'Иванов', firstname = 'Иван', middlename = 'Иванович' WHERE login = 'admin';
UPDATE employees SET lastname = 'Петрова', firstname = 'Мария', middlename = 'Сергеевна' WHERE login = 'teacher';
UPDATE employees SET lastname = 'Сидоров', firstname = 'Алексей', middlename = 'Вадимович' WHERE login = 'head';
UPDATE employees SET lastname = 'Кузнецов', firstname = 'Андрей', middlename = 'Петрович' WHERE login = 'kuznetsov_a';
UPDATE employees SET lastname = 'Смирнова', firstname = 'Елена', middlename = 'Игоревна' WHERE login = 'smirnova_e';
UPDATE employees SET lastname = 'Новиков', firstname = 'Дмитрий', middlename = 'Александрович' WHERE login = 'novikov_d';

UPDATE disciplines SET disciplinename = 'Базы Данных' WHERE disciplineid = 1;
UPDATE disciplines SET disciplinename = 'Разработка ПО' WHERE disciplineid = 2;
UPDATE disciplines SET disciplinename = 'Математический анализ' WHERE disciplineid = 3;
UPDATE disciplines SET disciplinename = 'Квантовая физика' WHERE disciplineid = 4;

UPDATE students SET lastname = 'Павлов', firstname = 'Артем', middlename = 'Егорович' WHERE studentid = 1;
UPDATE students SET lastname = 'Лисицына', firstname = 'Анна', middlename = 'Олеговна' WHERE studentid = 2;
UPDATE students SET lastname = 'Беляев', firstname = 'Игорь', middlename = 'Дмитриевич' WHERE studentid = 3;

UPDATE studentgroups SET groupname = 'ИП-21' WHERE groupid = 1;
UPDATE studentgroups SET groupname = 'М-11' WHERE groupid = 2;
