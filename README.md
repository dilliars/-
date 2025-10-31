# Dance Studio Management API

ASP.NET Core 9.0 Web API для управления танцевальной студией.

## Технологии

- ASP.NET Core 9.0
- Entity Framework Core 9.0
- ASP.NET Core Identity
- JWT Bearer Authentication
- SQL Server

## База данных

- Сервер: DESKTOP-BGLD081\SQLEXPRESS
- База данных: DanceStudioDB
- Строка подключения настраивается в `appsettings.json`

## Структура проекта

```
DanceStudioAPI/
├── Controllers/          # API контроллеры
│   ├── AuthController.cs
│   ├── BookingsController.cs
│   ├── DanceStylesController.cs
│   ├── ScheduleItemsController.cs
│   ├── AttendancesController.cs
│   ├── TariffsController.cs
│   ├── PaymentsController.cs
│   ├── ReviewsController.cs
│   ├── StudioInfoController.cs
│   └── PromotionsController.cs
├── Models/              # Entity модели
├── Data/                # DbContext
├── DTOs/                # Data Transfer Objects
├── Services/            # Бизнес-логика
└── Program.cs          # Конфигурация приложения
```

## Основные сущности

### 1. ApplicationUser (User)
- Роли: Ученик, Тренер, Администратор
- Участвует в записях, посещаемости и оплатах

### 2. DanceStyle (Танцевальное направление)
- Примеры: хип-хоп, балет, стретчинг
- Используется для расписания

### 3. ScheduleItem (Занятие)
- Конкретный слот в расписании
- День недели, время начала и окончания
- Может быть рекуррентным

### 4. Booking (Запись на занятие)
- Фиксирует намерение пользователя
- Поддерживает отмену

### 5. Attendance (Посещаемость)
- Фиксирует факт присутствия

### 6. Tariff (Тариф)
- Стоимость, количество занятий
- Срок действия абонемента

### 7. Payment (Оплата)
- Финансовая транзакция по тарифу

### 8. Review (Отзыв)
- Текст, оценка, имя автора
- Модерация (IsApproved)

### 9. StudioInfo (Информация о студии)
- Адрес, контакты, часы работы

### 10. Promotion (Акции)
- Временные предложения с датами

## Эндпоинты API

### Аутентификация
- `POST /api/auth/register` - Регистрация
- `POST /api/auth/login` - Вход

### Танцевальные направления (DanceStyles)
- `GET /api/dancestyles` - Получить все направления (public)
- `GET /api/dancestyles/{id}` - Получить направление (public)
- `POST /api/dancestyles` - Создать (Администратор)
- `PUT /api/dancestyles/{id}` - Обновить (Администратор)
- `DELETE /api/dancestyles/{id}` - Удалить (Администратор)

### Занятия (ScheduleItems)
- `GET /api/scheduleitems` - Получить расписание (public)
- `GET /api/scheduleitems/{id}` - Получить занятие (public)
- `POST /api/scheduleitems` - Создать (Администратор)
- `PUT /api/scheduleitems/{id}` - Обновить (Администратор, Тренер)
- `DELETE /api/scheduleitems/{id}` - Удалить (Администратор)

### Записи (Bookings)
- `GET /api/bookings` - Получить все записи
- `GET /api/bookings/{id}` - Получить запись
- `POST /api/bookings` - Создать запись (Ученик, Администратор)
- `PUT /api/bookings/{id}/cancel` - Отменить запись
- `DELETE /api/bookings/{id}` - Удалить (Администратор)

### Посещаемость (Attendances)
- `GET /api/attendances` - Получить посещаемость (Тренер, Администратор)
- `POST /api/attendances` - Создать отметку (Тренер, Администратор)
- `PUT /api/attendances/{id}` - Обновить (Тренер, Администратор)

### Тарифы (Tariffs)
- `GET /api/tariffs` - Получить все тарифы (public)
- `GET /api/tariffs/{id}` - Получить тариф (public)
- `POST /api/tariffs` - Создать (Администратор)
- `PUT /api/tariffs/{id}` - Обновить (Администратор)
- `DELETE /api/tariffs/{id}` - Удалить (Администратор)

### Оплаты (Payments)
- `GET /api/payments` - Получить платежи
- `POST /api/payments` - Создать оплату (Администратор)
- `GET /api/payments/{id}` - Получить оплату

### Отзывы (Reviews)
- `GET /api/reviews` - Получить одобренные отзывы (public)
- `POST /api/reviews` - Создать отзыв (Ученик)
- `PUT /api/reviews/{id}/approve` - Одобрить (Администратор)
- `PUT /api/reviews/{id}/reject` - Отклонить (Администратор)

### Информация о студии (StudioInfo)
- `GET /api/studioinfo` - Получить информацию (public)
- `PUT /api/studioinfo` - Обновить (Администратор)

### Акции (Promotions)
- `GET /api/promotions` - Получить активные акции (public)
- `GET /api/promotions/all` - Получить все акции (Администратор)
- `POST /api/promotions` - Создать (Администратор)
- `PUT /api/promotions/{id}` - Обновить (Администратор)
- `DELETE /api/promotions/{id}` - Удалить (Администратор)

## Авторизация

API использует JWT Bearer tokens. После регистрации/входа получаете токен в ответе:

```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "user@example.com",
  "firstName": "Иван",
  "lastName": "Иванов",
  "role": "Ученик"
}
```

Используйте токен в заголовке:
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

## Роли и права доступа

### Ученик (Student)
- Просмотр расписания
- Запись/отмена записи на занятия
- Просмотр своих платежей и посещаемости
- Создание отзывов

### Тренер (Trainer)
- Просмотр своего расписания
- Отметка посещаемости учеников
- Просмотр списка учеников
- Комментарии к занятиям

### Администратор (Administrator)
- Полный доступ ко всем модулям
- Управление пользователями
- Управление направлениями, расписанием, тарифами
- Управление публичной информацией
- Модерация отзывов

### Публичный доступ
- Информация о студии
- Расписание занятий
- Танцевальные направления
- Тарифы
- Одобренные отзывы
- Активные акции

## Настройка

1. Убедитесь, что SQL Server запущен
2. Обновите строку подключения в `appsettings.json` при необходимости
3. Запустите приложение:
```bash
dotnet run
```
4. API будет доступен по адресу: `https://localhost:5001` или `http://localhost:5000`

## Миграции

Создание миграции:
```bash
dotnet ef migrations add MigrationName
```

Применение миграции:
```bash
dotnet ef database update
```

## Разработка

- Проект создан на .NET 9.0
- Использует ASP.NET Core Identity для аутентификации
- Entity Framework Core для работы с базой данных
- JWT Bearer tokens для авторизации
- Role-based authorization для контроля доступа

## Пример запроса

### Регистрация пользователя
```bash
POST /api/auth/register
Content-Type: application/json

{
  "email": "student@example.com",
  "password": "Password123!",
  "firstName": "Иван",
  "lastName": "Иванов",
  "role": "Ученик"
}
```

### Создание танцевального направления
```bash
POST /api/dancestyles
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "Хип-хоп",
  "description": "Современный танцевальный стиль"
}
```

## Лицензия

MIT



