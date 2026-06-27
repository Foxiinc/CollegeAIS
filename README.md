# College AIS — локальный запуск

## 1. PostgreSQL (Docker)

Контейнер `postgres` слушает порт **5433** на хосте.

```powershell
docker start postgres
```

Первичная инициализация (один раз). **Важно:** не передавайте SQL через PowerShell-пайп — кириллица испортится. Копируйте файл в контейнер:

```powershell
docker exec postgres psql -U postgres -c "CREATE DATABASE college_ais_db;"
docker cp database\init.sql postgres:/tmp/init.sql
docker exec postgres psql -U postgres -d college_ais_db -f /tmp/init.sql
```

Дополнительные группы и студенты (22 на группу):

```powershell
docker cp database\seed-groups-students.sql postgres:/tmp/seed-groups-students.sql
docker exec postgres psql -U postgres -d college_ais_db -f /tmp/seed-groups-students.sql
```

Строка подключения: `Host=localhost;Port=5433;Database=college_ais_db;Username=postgres;Password=mysecretpassword`

## 2. Бэкенд

```powershell
cd AIS.WebApi
dotnet dev-certs https --trust
dotnet run --launch-profile https
```

Swagger: https://localhost:7234/swagger

## 3. Фронтенд

```powershell
cd ais-frontend
npm install
npm run dev
```

Откройте: http://localhost:61520

## 4. Тесты

```powershell
dotnet test CollegeTests
```

## Учётные записи

| Логин | Пароль | Роль |
|-------|--------|------|
| admin | admin123 | Администратор |
| teacher | teacher123 | Преподаватель |
| head | head123 | Заведующий отделением |
| kuznetsov_a | pass123 | Преподаватель (журнал ИП-21) |

## Visual Studio

Solution → Properties → Multiple startup projects → **Start** для `AIS.WebApi` и `ais-frontend`.
