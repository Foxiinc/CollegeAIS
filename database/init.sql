-- College AIS — инициализация БД PostgreSQL
-- Выполнить после создания базы college_ais_db

CREATE TABLE statuses (
    statusid SERIAL PRIMARY KEY,
    statusname VARCHAR(50) NOT NULL
);

CREATE TABLE specialties (
    specialtyid SERIAL PRIMARY KEY,
    specialtyname VARCHAR(100) NOT NULL
);

CREATE TABLE roles (
    roleid SERIAL PRIMARY KEY,
    rolename VARCHAR(50) UNIQUE NOT NULL
);

CREATE TABLE employees (
    employeeid SERIAL PRIMARY KEY,
    lastname VARCHAR(50) NOT NULL,
    firstname VARCHAR(50) NOT NULL,
    middlename VARCHAR(50),
    email VARCHAR(100) UNIQUE NOT NULL,
    statusid INT REFERENCES statuses(statusid),
    specialtyid INT REFERENCES specialties(specialtyid),
    login VARCHAR(50) UNIQUE NOT NULL,
    password VARCHAR(100) NOT NULL,
    photopath TEXT,
    photodata BYTEA,
    roleid INT REFERENCES roles(roleid)
);

CREATE TABLE disciplines (
    disciplineid SERIAL PRIMARY KEY,
    disciplinename VARCHAR(150) NOT NULL,
    specialtyid INT REFERENCES specialties(specialtyid)
);

CREATE TABLE studentgroups (
    groupid SERIAL PRIMARY KEY,
    groupname VARCHAR(20) NOT NULL UNIQUE,
    specialtyid INT REFERENCES specialties(specialtyid),
    departmentheadid INT REFERENCES employees(employeeid)
);

CREATE TABLE students (
    studentid SERIAL PRIMARY KEY,
    lastname VARCHAR(50) NOT NULL,
    firstname VARCHAR(50) NOT NULL,
    middlename VARCHAR(50),
    groupid INT REFERENCES studentgroups(groupid)
);

CREATE TABLE academicloads (
    loadid SERIAL PRIMARY KEY,
    employeeid INT REFERENCES employees(employeeid),
    disciplineid INT REFERENCES disciplines(disciplineid),
    groupid INT REFERENCES studentgroups(groupid),
    CONSTRAINT unique_load UNIQUE (employeeid, disciplineid, groupid)
);

CREATE TABLE schedules (
    scheduleid SERIAL PRIMARY KEY,
    loadid INT REFERENCES academicloads(loadid),
    classdate DATE NOT NULL,
    classnumber INT NOT NULL,
    roomnumber VARCHAR(10)
);

CREATE TABLE journal (
    journalid SERIAL PRIMARY KEY,
    studentid INT REFERENCES students(studentid),
    scheduleid INT REFERENCES schedules(scheduleid),
    grade VARCHAR(5),
    comment TEXT
);

INSERT INTO statuses (statusname) VALUES
('Активен'), ('В отпуске'), ('Уволен');

INSERT INTO specialties (specialtyname) VALUES
('Программирование'), ('Математика'), ('Физика');

INSERT INTO roles (rolename) VALUES
('Admin'), ('Teacher'), ('DepartmentHead');

INSERT INTO employees (lastname, firstname, middlename, email, statusid, specialtyid, login, password, roleid) VALUES
('Иванов', 'Иван', 'Иванович', 'admin@mail.com', 1, 1, 'admin', 'admin123', (SELECT roleid FROM roles WHERE rolename = 'Admin')),
('Петрова', 'Мария', 'Сергеевна', 'teacher@mail.com', 1, 2, 'teacher', 'teacher123', (SELECT roleid FROM roles WHERE rolename = 'Teacher')),
('Сидоров', 'Алексей', 'Вадимович', 'head@mail.com', 1, 3, 'head', 'head123', (SELECT roleid FROM roles WHERE rolename = 'DepartmentHead')),
('Кузнецов', 'Андрей', 'Петрович', 'andrey.kuznetsov@mail.com', 1, 1, 'kuznetsov_a', 'pass123', (SELECT roleid FROM roles WHERE rolename = 'Teacher')),
('Смирнова', 'Елена', 'Игоревна', 'elena.smirnova@mail.com', 1, 2, 'smirnova_e', 'pass123', (SELECT roleid FROM roles WHERE rolename = 'Teacher')),
('Новиков', 'Дмитрий', 'Александрович', 'dmitry.novikov@mail.com', 1, 3, 'novikov_d', 'pass123', (SELECT roleid FROM roles WHERE rolename = 'Teacher'));

INSERT INTO disciplines (disciplinename, specialtyid) VALUES
('Базы Данных', 1),
('Разработка ПО', 1),
('Математический анализ', 2),
('Квантовая физика', 3);

INSERT INTO studentgroups (groupname, specialtyid, departmentheadid) VALUES
('ИП-21', 1, 3),
('М-11', 2, 3);

INSERT INTO students (lastname, firstname, middlename, groupid) VALUES
('Павлов', 'Артем', 'Егорович', 1),
('Лисицына', 'Анна', 'Олеговна', 1),
('Беляев', 'Игорь', 'Дмитриевич', 2);

INSERT INTO academicloads (employeeid, disciplineid, groupid) VALUES
(2, 3, 2),
(4, 1, 1),
(4, 2, 1);

-- Расписание на текущую неделю (для журнала преподавателя)
INSERT INTO schedules (loadid, classdate, classnumber, roomnumber) VALUES
(1, CURRENT_DATE, 2, '204'),
(1, CURRENT_DATE + 2, 3, '204'),
(2, CURRENT_DATE + 1, 1, '301'),
(2, CURRENT_DATE + 3, 4, '301'),
(3, CURRENT_DATE, 3, '105'),
(3, CURRENT_DATE + 1, 2, '105');

-- Примеры оценок в журнале
INSERT INTO journal (studentid, scheduleid, grade, comment) VALUES
(1, 3, '5', NULL),
(2, 3, '4', NULL),
(3, 1, '3', 'Пересдача');
