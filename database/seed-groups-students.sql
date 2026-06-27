-- Исправление названий групп + новые группы + студенты (22 на группу)

UPDATE studentgroups SET groupname = 'ИП-21' WHERE groupid = 1;
UPDATE studentgroups SET groupname = 'М-11' WHERE groupid = 2;

INSERT INTO studentgroups (groupname, specialtyid, departmentheadid) VALUES
('ИП-22', 1, 3),
('ИП-23', 1, 3),
('М-12', 2, 3),
('Ф-11', 3, 3);

DELETE FROM journal;
DELETE FROM students;

DO $$
DECLARE
  g record;
  i int;
  surnames text[] := ARRAY[
    'Абрамов','Авдеев','Аксёнов','Алексеев','Андреев','Антонов','Архипов','Афанасьев','Баранов','Белов',
    'Богданов','Борисов','Васильев','Виноградов','Волков','Воронов','Гаврилов','Герасимов','Голубев','Григорьев',
    'Гусев','Давыдов','Данилов','Денисов','Егоров','Емельянов','Ефимов','Жуков','Зайцев','Захаров',
    'Иванов','Игнатьев','Ильин','Калинин','Кириллов','Ковалёв','Козлов','Комаров','Королёв','Кузнецов',
    'Куликов','Лазарев','Лебедев','Макаров','Медведев','Михайлов','Морозов','Никитин','Новиков','Орлов',
    'Павлов','Петров','Попов','Романов','Семёнов','Сергеев','Смирнов','Соколов','Степанов','Титов',
    'Фёдоров','Филиппов','Харитонов','Цветков','Чернов','Ширяев','Щербаков','Яковлев'
  ];
  male_first text[] := ARRAY[
    'Александр','Алексей','Андрей','Антон','Артём','Борис','Вадим','Виктор','Дмитрий','Егор',
    'Иван','Игорь','Кирилл','Максим','Михаил','Никита','Павел','Роман','Сергей','Фёдор'
  ];
  male_mid text[] := ARRAY[
    'Александрович','Алексеевич','Андреевич','Дмитриевич','Иванович',
    'Петрович','Сергеевич','Вадимович','Олегович','Егорович'
  ];
  female_first text[] := ARRAY[
    'Анна','Валерия','Виктория','Дарья','Екатерина','Елена','Ирина','Ксения','Мария','Наталья',
    'Ольга','Полина','София','Татьяна','Юлия','Алина','Вероника','Диана','Кристина','Людмила'
  ];
  female_mid text[] := ARRAY[
    'Александровна','Алексеевна','Андреевна','Дмитриевна','Ивановна',
    'Петровна','Сергеевна','Олеговна','Егоровна','Вадимовна'
  ];
  idx int;
  students_per_group int := 22;
BEGIN
  FOR g IN SELECT groupid FROM studentgroups ORDER BY groupid LOOP
    FOR i IN 1..students_per_group LOOP
      idx := ((g.groupid - 1) * students_per_group + i - 1) % array_length(surnames, 1) + 1;
      IF i % 3 = 0 THEN
        INSERT INTO students (lastname, firstname, middlename, groupid)
        VALUES (
          surnames[idx],
          female_first[1 + ((g.groupid + i) % array_length(female_first, 1))],
          female_mid[1 + ((g.groupid + i) % array_length(female_mid, 1))],
          g.groupid
        );
      ELSE
        INSERT INTO students (lastname, firstname, middlename, groupid)
        VALUES (
          surnames[idx],
          male_first[1 + ((g.groupid + i) % array_length(male_first, 1))],
          male_mid[1 + ((g.groupid + i) % array_length(male_mid, 1))],
          g.groupid
        );
      END IF;
    END LOOP;
  END LOOP;
END $$;

-- Примеры оценок для журнала (первые занятия)
INSERT INTO journal (studentid, scheduleid, grade, comment)
SELECT s.studentid, 3, (ARRAY['3','4','4','5','5'])[1 + (s.studentid % 5)], NULL
FROM students s
WHERE s.groupid = 1
LIMIT 15;

INSERT INTO journal (studentid, scheduleid, grade, comment)
SELECT s.studentid, 1, (ARRAY['3','4','5','5','Н'])[1 + (s.studentid % 5)], NULL
FROM students s
WHERE s.groupid = 2
LIMIT 12;
